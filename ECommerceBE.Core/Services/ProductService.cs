using ECommerceBE.Infrastructure.Interfaces;
using ECommerceBE.Models.ViewModels;

namespace ECommerceBE.Core.Services;

public class ProductService
{
    private readonly IProductRepository _productRepository;
    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<List<ProductDto>> GetAll()
    {
        var result = await _productRepository.GetAllProducts();
        return result;
    }
}
