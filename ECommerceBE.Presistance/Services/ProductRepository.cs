using ECommerceBE.Infrastructure.Interfaces;
using ECommerceBE.Models.ViewModels;
using ECommerceBE.Presistance.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerceBE.Presistance.Services
{
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationContext _context;

        public ProductRepository(ApplicationContext context)
        {
            _context = context;
        }

        public async Task<List<ProductDto>> GetAllProducts()
        {
            return await _context.Products
                .AsNoTracking()
                .Join(
                    _context.Categories,
                    p => p.CategoryId,
                    c => c.Id,
                    (p, c) => new ProductDto
                    {
                        Id = p.Id.ToString(),
                        Name = p.Name,
                        Description = p.Description,
                        Price = p.Price,
                        CategoryId = p.CategoryId.ToString(),
                        CategoryName = c.Name
                    })
                .ToListAsync();
        }
    }
}
