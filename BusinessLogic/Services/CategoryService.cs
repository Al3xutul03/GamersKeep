using AutoMapper;
using BusinessLogic.Models.Category;
using BusinessLogic.Services.Abstractions;
using Microsoft.EntityFrameworkCore;
using Repository.Entity;
using Repository.Enums.Behaviours;
using Repository.Repositories.Abstractions;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace BusinessLogic.Services;

/// <summary>
/// Service managing dynamic product categories (CRUD, slug normalization, and soft-deletion).
/// </summary>
public partial class CategoryService(
    ICategoryRepository categoryRepository,
    IProductCategoryRepository productCategoryRepository,
    IMapper mapper) : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository = categoryRepository;
    private readonly IProductCategoryRepository _productCategoryRepository = productCategoryRepository;
    private readonly IMapper _mapper = mapper;

    /// <inheritdoc />
    public async Task<IReadOnlyList<CategoryDto>> GetAllActiveAsync()
    {
        var categories = await _categoryRepository.GetAllActiveAsync();
        return categories.Select(c => _mapper.Map<CategoryDto>(c)).ToList();
    }

    /// <inheritdoc />
    public async Task<CategoryDto?> GetByIdAsync(ulong id)
    {
        var category = await _categoryRepository.GetByIdAsync(
            id,
            IncludeBehaviour.GivenIncludes,
            q => q.Include(c => c.Products).ThenInclude(pc => pc.Product));

        if (category == null || category.DeletedAt != null)
        {
            return null;
        }

        return _mapper.Map<CategoryDto>(category);
    }

    /// <inheritdoc />
    public async Task<CategoryDto?> GetBySlugAsync(string slug)
    {
        if (string.IsNullOrWhiteSpace(slug))
        {
            return null;
        }

        var normalized = GenerateSlug(slug);
        if (string.IsNullOrEmpty(normalized))
        {
            return null;
        }

        var category = await _categoryRepository.GetBySlugAsync(normalized);
        if (category == null)
        {
            return null;
        }

        return await GetByIdAsync(category.Id);
    }

    /// <inheritdoc />
    public async Task<CategoryDto> CreateAsync(CategoryCreateModel model)
    {
        var (name, description, rawSlug) = ValidateAndNormalizeInputs(model.Name, model.Description, model.Slug);

        var activeCategories = await _categoryRepository.GetAllActiveAsync();
        if (activeCategories.Any(c => string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException($"Există deja o categorie activă cu numele '{name}'.");
        }

        if (!string.IsNullOrWhiteSpace(model.Slug) &&
            activeCategories.Any(c => string.Equals(c.Slug, rawSlug, StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException($"Slug-ul '{rawSlug}' este deja folosit de o altă categorie activă.");
        }

        var uniqueSlug = await EnsureUniqueSlugAsync(rawSlug, excludeId: null);
        var now = DateTime.UtcNow;

        var entity = new Category
        {
            Name = name,
            Slug = uniqueSlug,
            Description = description,
            CreatedAt = now,
            UpdatedAt = now
        };

        await _categoryRepository.AddAsync(entity);
        await _categoryRepository.SaveAsync();

        return _mapper.Map<CategoryDto>(entity);
    }

    /// <inheritdoc />
    public async Task<CategoryDto?> UpdateAsync(CategoryUpdateModel model)
    {
        var entity = await _categoryRepository.GetByIdAsync(
            model.Id,
            IncludeBehaviour.GivenIncludes,
            q => q.Include(c => c.Products).ThenInclude(pc => pc.Product));

        if (entity == null || entity.DeletedAt != null)
        {
            return null;
        }

        var (name, description, rawSlug) = ValidateAndNormalizeInputs(model.Name, model.Description, model.Slug);

        var activeCategories = await _categoryRepository.GetAllActiveAsync();
        if (activeCategories.Any(c => c.Id != model.Id && string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException($"Există deja o altă categorie activă cu numele '{name}'.");
        }

        if (!string.IsNullOrWhiteSpace(model.Slug) &&
            activeCategories.Any(c => c.Id != model.Id && string.Equals(c.Slug, rawSlug, StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException($"Slug-ul '{rawSlug}' este deja folosit de o altă categorie activă.");
        }

        var uniqueSlug = await EnsureUniqueSlugAsync(rawSlug, excludeId: model.Id);

        entity.Name = name;
        entity.Slug = uniqueSlug;
        entity.Description = description;
        entity.UpdatedAt = DateTime.UtcNow;

        _categoryRepository.Update(entity);
        await _categoryRepository.SaveAsync();

        return _mapper.Map<CategoryDto>(entity);
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(ulong id)
    {
        var entity = await _categoryRepository.GetByIdAsync(id, IncludeBehaviour.NoInclude);
        if (entity == null || entity.DeletedAt != null)
        {
            return false;
        }

        await _productCategoryRepository.RemoveByCategoryIdAsync(id);

        var now = DateTime.UtcNow;
        entity.DeletedAt = now;
        entity.UpdatedAt = now;

        _categoryRepository.Update(entity);
        await _categoryRepository.SaveAsync();

        return true;
    }

    /// <summary>
    /// Converts an arbitrary category name or raw slug into a clean URL-safe kebab-case slug.
    /// </summary>
    public static string GenerateSlug(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return string.Empty;
        }

        var replaced = input
            .Trim()
            .Replace("&", " and ", StringComparison.Ordinal)
            .Replace("ș", "s", StringComparison.OrdinalIgnoreCase)
            .Replace("ț", "t", StringComparison.OrdinalIgnoreCase)
            .Replace("ş", "s", StringComparison.OrdinalIgnoreCase)
            .Replace("ţ", "t", StringComparison.OrdinalIgnoreCase);

        var normalized = replaced.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(normalized.Length);

        foreach (var ch in normalized)
        {
            var category = CharUnicodeInfo.GetUnicodeCategory(ch);
            if (category != UnicodeCategory.NonSpacingMark)
            {
                sb.Append(char.ToLowerInvariant(ch));
            }
        }

        var ascii = sb.ToString().Normalize(NormalizationForm.FormC);
        var slug = NonAlphaNumericRegex().Replace(ascii, "-").Trim('-');

        if (slug.Length > 90)
        {
            slug = slug[..90].TrimEnd('-');
        }

        return slug;
    }

    private static (string Name, string Description, string Slug) ValidateAndNormalizeInputs(
        string? rawName,
        string? rawDescription,
        string? rawSlug)
    {
        if (string.IsNullOrWhiteSpace(rawName))
        {
            throw new ArgumentException("Numele categoriei este obligatoriu.", nameof(rawName));
        }

        var name = rawName.Trim();
        if (name.Length > 100)
        {
            throw new ArgumentException("Numele categoriei nu poate depăși 100 de caractere.", nameof(rawName));
        }

        if (string.IsNullOrWhiteSpace(rawDescription))
        {
            throw new ArgumentException("Descrierea categoriei este obligatorie.", nameof(rawDescription));
        }

        var description = rawDescription.Trim();
        var slugSource = string.IsNullOrWhiteSpace(rawSlug) ? name : rawSlug;
        var slug = GenerateSlug(slugSource);

        if (string.IsNullOrEmpty(slug))
        {
            throw new ArgumentException("Nu s-a putut genera un slug valid pentru categorie.", nameof(rawSlug));
        }

        return (name, description, slug);
    }

    private async Task<string> EnsureUniqueSlugAsync(string baseSlug, ulong? excludeId)
    {
        var candidate = baseSlug;
        var suffix = 2;

        while (await _categoryRepository.SlugExistsAsync(candidate, excludeId))
        {
            candidate = $"{baseSlug}-{suffix}";
            suffix++;
        }

        return candidate;
    }

    [GeneratedRegex("[^a-z0-9]+")]
    private static partial Regex NonAlphaNumericRegex();
}
