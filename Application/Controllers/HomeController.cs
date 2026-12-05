using Application.Models;
using BusinessLogic.Models.Category;
using BusinessLogic.Services.Abstractions;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Application.Controllers;

public class HomeController(ICategoryService categoryService) : Controller
{
    public async Task<IActionResult> Index()
    {
        IReadOnlyList<CategoryDto> categories;
        try
        {
            categories = await categoryService.GetAllActiveAsync();
        }
        catch
        {
            categories = Array.Empty<CategoryDto>();
        }

        return View(categories);
    }

    public IActionResult Status(int id)
    {
        return View(id);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
