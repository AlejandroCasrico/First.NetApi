using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApiEcommerce.Data;
using ApiEcommerce.Models;
using ApiEcommerce.Repository.IRepository;
using Microsoft.EntityFrameworkCore;

namespace ApiEcommerce.Repository
{
    public class ProductRepository : IProductRepository
    {
        public readonly ApplicationDbContext _db;
        public ProductRepository(ApplicationDbContext db)
        {
            _db = db;
        }
        public bool BuyProduct(string name, int quentity)
        {
            if(string.IsNullOrWhiteSpace(name) || quentity <= 0)
            {
                return false;
            }
            var product = _db.Products.FirstOrDefault(p=>p.Name!.ToLower().Trim() == name.ToLower().Trim());
            if(product is null || product.Stock < quentity )
            {
                return false;
            }
            product.Stock-=quentity;
            _db.Products.Update(product);
            return Save();
        }

        public bool CreateProduct(Product product)
        {
            if(product is null)
            {
                return false;
            }
            product.CreationDate = DateTime.Now;
            product.UpdateDate = DateTime.Now;
            _db.Products.Add(product);
            return Save();
        }

        public bool DeleteProduct(Product product)
        {
              if(product is null)
            {
                return false;
            }
            _db.Products.Remove(product);
            return Save();
        }

        public Product? GetProduct(int id)
        {
            if(id <= 0)
            {
                return null;
            }
            return _db.Products.Include(p=>p.Category).FirstOrDefault(p=> p.ProductId == id);
        }

        public ICollection<Product> GetProducts()
        {
          return _db.Products.Include(p=>p.Category).OrderBy(p=> p.Name).ToList();
        }

        public async Task<IEnumerable<Product>> GetProductsAsync(int pageNumber, int pageSize)
        {
           return await _db.Products
                .Include(p => p.Category)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public ICollection<Product> GetProductsForCategory(int categoryId)
        {
            if(categoryId <= 0)
            {
                return new List<Product>();
            }
            return _db.Products.Include(p=>p.Category).Where(p=>p.CategoryId == categoryId).OrderBy(p => p.Name).ToList();
        }

        public async Task<int> GetTotalCountAsync()
        {
           return await _db.Products.CountAsync();
        }

        public bool ProductExists(int id)
        {
            if(id <= 0)
            {
              return false;
            }
            return _db.Products.Any(p => p.ProductId == id);
        }

        public bool ProductExists(string name)
        {
              if(string.IsNullOrWhiteSpace(name))
            {
              return false;
            }
            return _db.Products.Any(p => p.Name!.ToLower().Trim() == name.ToLower().Trim());
        }

        public bool Save()
        {
           return _db.SaveChanges() >= 0;
        }

        public ICollection<Product> SearchProducts(string searchTerm)
        {
            var searchTermLower =searchTerm.ToLower().Trim();
            IQueryable<Product> query = _db.Products;
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Include(p=>p.Category)
                .Where(p => p.Name!.ToLower().Trim().Contains(searchTermLower)
                 || p.Descripcion!.ToLower().Trim().Contains(searchTermLower));
            } 
            return query.OrderBy(p => p.Name).ToList();
        }

        public bool UpdateProduct(Product product)
        {
           if(product is null)
            {
                return false;
            }
            product.UpdateDate = DateTime.Now;
            _db.Products.Update(product);
            return Save();
        }
    }
}