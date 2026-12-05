using Application.Models.Admin;
using Application.Security;
using Application.Services.Abstractions;
using BusinessLogic.Models.Category;
using BusinessLogic.Models.Product;
using BusinessLogic.Services.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Repository.Enums.Types;
using System.Security.Claims;

namespace Application.Controllers;

[Authorize(Policy = AdminAuthorizationPolicies.AdminOnly)]
[Route("admin")]
public class AdminController(
    IOrderService orderService,
    IProductService productService,
    ICategoryService categoryService,
    IImageStorageService imageStorageService,
    IReviewService? reviewService = null) : Controller
{
    private readonly IOrderService _orderService = orderService;
    private readonly IProductService _productService = productService;
    private readonly ICategoryService _categoryService = categoryService;
    private readonly IImageStorageService _imageStorageService = imageStorageService;
    private readonly IReviewService? _reviewService = reviewService;

    // ---- Dashboard ----

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var metrics = await _orderService.GetAdminDashboardMetricsAsync();
        var vm = new AdminDashboardViewModel(
            metrics.OrdersToday,
            metrics.RevenueLast7Days,
            metrics.AwaitingShipment,
            metrics.LowStockCount,
            metrics.RecentOrders);
        return View(vm);
    }

    // ---- Orders ----

    [HttpGet("orders")]
    public async Task<IActionResult> Orders([FromQuery] OrderStatusType? status)
    {
        var orders = await _orderService.GetAllOrdersForAdminAsync(status);
        return View(new AdminOrdersViewModel(orders, status));
    }

    [HttpGet("orders/{orderNumber}")]
    public async Task<IActionResult> OrderDetails(string orderNumber)
    {
        var adminId = GetCurrentUserId();
        var order = await _orderService.GetOrderByNumberAsync(adminId, orderNumber, isAdmin: true);
        if (order == null)
        {
            return NotFound();
        }

        var allowed = _orderService.GetAllowedAdminTransitions(order.Status);
        return View(new AdminOrderDetailsViewModel(order, allowed));
    }

    [HttpPost("orders/{orderId:long}/status"), ValidateAntiForgeryToken]
    public async Task<IActionResult> TransitionOrderStatus(
        ulong orderId,
        [FromForm] OrderStatusType targetStatus,
        [FromForm] string? returnUrl = null)
    {
        var adminId = GetCurrentUserId();
        var result = await _orderService.TransitionOrderStatusAsync(orderId, targetStatus, adminId, isAdmin: true);

        if (result.Success)
        {
            TempData["AdminSuccess"] = $"Statusul comenzii a fost actualizat la „{FormatStatusLabel(result.NewStatus ?? targetStatus)}”.";
        }
        else
        {
            TempData["AdminError"] = result.ErrorMessage ?? "Nu s-a putut actualiza statusul comenzii.";
        }

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }

        return RedirectToAction(nameof(Orders));
    }

    // ---- Products CRUD ----

    [HttpGet("products")]
    public async Task<IActionResult> Products([FromQuery] string? q, [FromQuery] ulong? categoryId)
    {
        var products = await _productService.GetAllAdminAsync(q, categoryId);
        var categories = await _categoryService.GetAllActiveAsync();
        return View(new AdminProductsViewModel(products, categories, q, categoryId));
    }

    [HttpGet("products/create")]
    public async Task<IActionResult> CreateProduct()
    {
        var vm = new AdminProductFormViewModel
        {
            AvailableCategories = await _categoryService.GetAllActiveAsync()
        };
        return View("ProductForm", vm);
    }

    [HttpPost("products/create"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateProduct(AdminProductFormViewModel vm)
    {
        vm.AvailableCategories = await _categoryService.GetAllActiveAsync();

        if (!ModelState.IsValid)
        {
            return View("ProductForm", vm);
        }

        IReadOnlyList<string> uploadedUrls = [];
        try
        {
            if (vm.NewImages is { Count: > 0 })
            {
                uploadedUrls = await _imageStorageService.SaveProductImagesAsync(vm.NewImages);
            }

            await _productService.CreateProductAsync(new ProductCreateModel(
                vm.Name,
                vm.AgeRating,
                vm.Description,
                vm.Price,
                vm.Stock,
                vm.SelectedCategoryIds,
                uploadedUrls.ToList()));

            TempData["AdminSuccess"] = $"Produsul „{vm.Name.Trim()}” a fost creat.";
            return RedirectToAction(nameof(Products));
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            foreach (var url in uploadedUrls)
            {
                await _imageStorageService.DeleteProductImageAsync(url);
            }

            ModelState.AddModelError(string.Empty, ex.Message);
            return View("ProductForm", vm);
        }
    }

    [HttpGet("products/{id:long}/edit")]
    public async Task<IActionResult> EditProduct(ulong id)
    {
        var product = await _productService.GetByIdAsync(id);
        if (product == null)
        {
            return NotFound();
        }

        var vm = new AdminProductFormViewModel
        {
            Id = product.Id,
            Name = product.Name,
            AgeRating = product.AgeRating,
            Description = product.Description,
            Price = product.Price,
            Stock = product.Stock,
            SelectedCategoryIds = product.CategoryIds.ToList(),
            ExistingImages = product.Images.ToList(),
            AvailableCategories = await _categoryService.GetAllActiveAsync()
        };

        return View("ProductForm", vm);
    }

    [HttpPost("products/{id:long}/edit"), ValidateAntiForgeryToken]
    public async Task<IActionResult> EditProduct(ulong id, AdminProductFormViewModel vm)
    {
        vm.Id = id;
        vm.AvailableCategories = await _categoryService.GetAllActiveAsync();

        var existingProduct = await _productService.GetByIdAsync(id);
        if (existingProduct == null)
        {
            return NotFound();
        }

        vm.ExistingImages = existingProduct.Images.ToList();

        if (!ModelState.IsValid)
        {
            return View("ProductForm", vm);
        }

        IReadOnlyList<string> newlyUploadedUrls = [];
        try
        {
            if (vm.NewImages is { Count: > 0 })
            {
                newlyUploadedUrls = await _imageStorageService.SaveProductImagesAsync(vm.NewImages);
            }

            var removedSet = (vm.RemovedImages ?? []).ToHashSet(StringComparer.OrdinalIgnoreCase);
            var finalImages = existingProduct.Images
                .Where(url => !removedSet.Contains(url))
                .Concat(newlyUploadedUrls)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            var removedUrls = await _productService.UpdateProductAsync(new ProductUpdateModel(
                id,
                vm.Name,
                vm.AgeRating,
                vm.Description,
                vm.Price,
                vm.Stock,
                vm.SelectedCategoryIds,
                finalImages));

            foreach (var url in removedUrls)
            {
                await _imageStorageService.DeleteProductImageAsync(url);
            }

            TempData["AdminSuccess"] = $"Produsul „{vm.Name.Trim()}” a fost actualizat.";
            return RedirectToAction(nameof(Products));
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or KeyNotFoundException)
        {
            foreach (var url in newlyUploadedUrls)
            {
                await _imageStorageService.DeleteProductImageAsync(url);
            }

            ModelState.AddModelError(string.Empty, ex.Message);
            return View("ProductForm", vm);
        }
    }

    [HttpPost("products/{id:long}/delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteProduct(ulong id)
    {
        try
        {
            var formerImages = await _productService.DeleteProductAsync(id);
            foreach (var url in formerImages)
            {
                await _imageStorageService.DeleteProductImageAsync(url);
            }

            TempData["AdminSuccess"] = "Produsul a fost șters din catalog.";
        }
        catch (KeyNotFoundException)
        {
            TempData["AdminError"] = "Produsul nu a fost găsit.";
        }

        return RedirectToAction(nameof(Products));
    }

    // ---- Categories CRUD ----

    [HttpGet("categories")]
    public async Task<IActionResult> Categories()
    {
        var categories = await _categoryService.GetAllActiveAsync();
        return View(new AdminCategoriesViewModel(categories, new AdminCategoryFormViewModel()));
    }

    [HttpPost("categories/create"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCategory([Bind(Prefix = "NewCategory")] AdminCategoryFormViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            var categories = await _categoryService.GetAllActiveAsync();
            return View("Categories", new AdminCategoriesViewModel(categories, vm));
        }

        try
        {
            var created = await _categoryService.CreateAsync(new CategoryCreateModel(vm.Name, vm.Description, vm.Slug));
            TempData["AdminSuccess"] = $"Categoria „{created.Name}” a fost creată.";
            return RedirectToAction(nameof(Categories));
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            var categories = await _categoryService.GetAllActiveAsync();
            return View("Categories", new AdminCategoriesViewModel(categories, vm));
        }
    }

    [HttpGet("categories/{id:long}/edit")]
    public async Task<IActionResult> EditCategory(ulong id)
    {
        var category = await _categoryService.GetByIdAsync(id);
        if (category == null)
        {
            return NotFound();
        }

        return View(new AdminCategoryFormViewModel
        {
            Id = category.Id,
            Name = category.Name,
            Slug = category.Slug,
            Description = category.Description
        });
    }

    [HttpPost("categories/{id:long}/edit"), ValidateAntiForgeryToken]
    public async Task<IActionResult> EditCategory(ulong id, AdminCategoryFormViewModel vm)
    {
        vm.Id = id;
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        try
        {
            var updated = await _categoryService.UpdateAsync(new CategoryUpdateModel(id, vm.Name, vm.Description, vm.Slug));
            if (updated == null)
            {
                return NotFound();
            }

            TempData["AdminSuccess"] = $"Categoria „{updated.Name}” a fost actualizată.";
            return RedirectToAction(nameof(Categories));
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(vm);
        }
    }

    [HttpPost("categories/{id:long}/delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCategory(ulong id)
    {
        var deleted = await _categoryService.DeleteAsync(id);
        if (deleted)
        {
            TempData["AdminSuccess"] = "Categoria a fost ștearsă.";
        }
        else
        {
            TempData["AdminError"] = "Categoria nu a fost găsită.";
        }

        return RedirectToAction(nameof(Categories));
    }

    // ---- Reviews Moderation ----

    [HttpGet("reviews")]
    public async Task<IActionResult> Reviews([FromQuery] bool? isHidden = null, [FromQuery] ulong? productId = null)
    {
        if (_reviewService == null)
        {
            throw new InvalidOperationException("IReviewService is not configured.");
        }

        var reviews = await _reviewService.GetAllForAdminAsync(isHidden, productId);
        return View(new AdminReviewsViewModel(reviews, isHidden, productId));
    }

    [HttpPost("reviews/{reviewId:long}/visibility"), ValidateAntiForgeryToken]
    public async Task<IActionResult> SetReviewVisibility(
        ulong reviewId,
        [FromForm] bool isHidden,
        [FromForm] string? returnUrl = null)
    {
        if (_reviewService == null)
        {
            throw new InvalidOperationException("IReviewService is not configured.");
        }

        var updated = await _reviewService.SetVisibilityAsync(reviewId, isHidden);
        if (updated == null)
        {
            TempData["AdminError"] = "Recenzia nu a fost găsită.";
        }
        else
        {
            TempData["AdminSuccess"] = isHidden
                ? "Recenzia a fost ascunsă."
                : "Recenzia a fost făcută vizibilă.";
        }

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }

        return RedirectToAction(nameof(Reviews));
    }

    private ulong GetCurrentUserId()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return ulong.TryParse(claim, out var id) ? id : 0;
    }

    private static string FormatStatusLabel(OrderStatusType status) => status switch
    {
        OrderStatusType.Unpaid => "Neplătită",
        OrderStatusType.Paid => "Plătită",
        OrderStatusType.Shipped => "Expediată",
        OrderStatusType.Delivered => "Livrată",
        OrderStatusType.Cancelled => "Anulată",
        _ => status.ToString()
    };
}
