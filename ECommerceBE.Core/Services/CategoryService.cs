using ECommerceBE.Infrastructure.Interfaces;
using ECommerceBE.Models.ViewModels;

namespace ECommerceBE.Core.Services;

public class CategoryService
{
    private readonly ICategoryRepository _categoryRepository;
    public CategoryService(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<List<CategoryDto>> GetAll()
    {
        var result = await _categoryRepository.GetAllCategories();
        return result;
    }
}
