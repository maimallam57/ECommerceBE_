using ECommerceBE.Infrastructure.Interfaces;
using ECommerceBE.Models.ViewModels;
using ECommerceBE.Presistance.Data;
using Microsoft.EntityFrameworkCore;
using System;

namespace ECommerceBE.Presistance.Services
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ApplicationContext _context;

        public CategoryRepository(ApplicationContext context)
        {
            _context = context;
        }

        public async Task<List<CategoryDto>> GetAllCategories()
        {
            return await _context.Categories
                .AsNoTracking()
                .Select(c => new CategoryDto
                {
                    Id = c.Id.ToString(),
                    Name = c.Name
                })
                .ToListAsync();
        }
    }
}
