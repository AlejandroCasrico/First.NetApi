using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApiEcommerce.Models;
using ApiEcommerce.Models.DTOs;

namespace ApiEcommerce.Repository.IRepository
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetProductsAsync(int pageNumber, int pageSize);
        Task<int> GetTotalCountAsync();
        ICollection<Product> GetProducts();
        ICollection<Product> GetProductsForCategory(int categoryId);
        ICollection<Product> SearchProducts(string searchTerm);
        Product? GetProduct(int id);
        bool BuyProduct(string name, int quentity);
        bool ProductExists (int id);
        bool ProductExists(string name);
        bool CreateProduct(Product product);
        bool UpdateProduct(Product product);
        bool DeleteProduct(Product product);

        bool Save();


    }
}