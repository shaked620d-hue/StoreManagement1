using BLL.Interfaces;
using DAL;
using DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace BLL.Services
{
    public class ProductService : IProductService
    {
        private readonly StoreDB _context;

        public ProductService(StoreDB context)
        {
            _context = context;
        }

        public async Task<List<Product>> GetAllAsync()
        {
            return await _context.Products
                .Include(p => p.Category)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<List<Product>> GetByCategoryIdAsync(int categoryId)
        {
            return await _context.Products
                .Where(p => p.CategoryId == categoryId)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Product> CreateAsync(Product product)
        {
            if (string.IsNullOrWhiteSpace(product.Name))
                throw new ArgumentException("שם המוצר הוא שדה חובה.", nameof(product.Name));

            if (product.Price < 0)
                throw new ArgumentException("מחיר מוצר לא יכול להיות שלילי.", nameof(product.Price));

            if (product.Stock < 0)
                throw new ArgumentException("מלאי לא יכול להיות שלילי.", nameof(product.Stock));

            var categoryExists = await _context.Categories.AnyAsync(c => c.Id == product.CategoryId);
            if (!categoryExists)
                throw new ArgumentException("הקטגוריה שנבחרה אינה קיימת.", nameof(product.CategoryId));

            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return product;
        }

        public async Task<bool> UpdateAsync(int id, Product product)
        {
            var existing = await _context.Products.FindAsync(id);
            if (existing == null)
                return false;

            if (string.IsNullOrWhiteSpace(product.Name))
                throw new ArgumentException("שם המוצר הוא שדה חובה.", nameof(product.Name));

            if (product.Price < 0)
                throw new ArgumentException("מחיר מוצר לא יכול להיות שלילי.", nameof(product.Price));

            if (product.Stock < 0)
                throw new ArgumentException("מלאי לא יכול להיות שלילי.", nameof(product.Stock));

            var categoryExists = await _context.Categories.AnyAsync(c => c.Id == product.CategoryId);
            if (!categoryExists)
                throw new ArgumentException("הקטגוריה שנבחרה אינה קיימת.", nameof(product.CategoryId));

            existing.Name = product.Name;
            existing.Price = product.Price;
            existing.Stock = product.Stock;
            existing.CategoryId = product.CategoryId;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _context.Products.FindAsync(id);
            if (existing == null)
                return false;

            _context.Products.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}