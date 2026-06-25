
using ECommerceBE.Models.ViewModels;

namespace ECommerceBE.Infrastructure.Interfaces
{
    public interface IProductRepository
    {
        Task<List<ProductDto>> GetAllProducts();
    }
}
