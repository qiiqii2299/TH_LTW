using Lab3_NguyenKhanhQuynh_2693.Models;

namespace Lab3_NguyenKhanhQuynh_2693.Repositories
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllAsync();
        Task<Product> GetByIdAsync(int id);
        Task AddAsync(Product product);
        Task UpdateAsync(Product product);
        Task DeleteAsync(int id);
    }
}
