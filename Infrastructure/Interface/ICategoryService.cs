using System;
using Domain.Dtos;
using Domain.Entities;

namespace Infrastructure.Interface;

public interface ICategoryService
{
    Task<List<Category>> GetCategoriesAsync();
    Task<Category?> GetCategoryByIdAsync(int id);
    Task CreateCategory(Category category);
    Task UpdateCategory(int id, Category category);
    Task DeleteCategory(int id);
    Task<List<GetCategoriesWithProducts>> GetCategoriesWithProductsAsync();
}
