using ShoppeApi.DTOs;
using ShoppeApi.Models;
using System.Collections.Generic;
using System.Threading.Tasks;


namespace ShoppeApi.Services.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(int id);
        Task<Product> CreateAsync(Product product);
        Task<bool> UpdateAsync(int id, Product product);
        Task<bool> DeleteAsync(int id);
    }
}