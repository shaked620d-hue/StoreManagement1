using DAL.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly StoreDB _context;
        public CategoryRepository(StoreDB context) {
            _context = context;

        }

        public  Category GetById(int id)
        {
            return _context.Categories.Include(c => c.Products).FirstOrDefault(c => c.Id == id);

        }
        public IEnumerable<Category> GetAll()
        {
            return _context.Categories.Include(c => c.Products).ToList();

        }
        public void Add(Category category)
        {
            _context.Categories.Add(category);
            _context.SaveChanges();
        }
    }
}
