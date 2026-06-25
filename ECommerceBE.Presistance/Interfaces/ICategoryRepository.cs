
using ECommerceBE.Models.ViewModels;

namespace ECommerceBE.Infrastructure.Interfaces
{
    public interface ICategoryRepository
    {
        Task<List<CategoryDto>> GetAllCategories();
    }
}
