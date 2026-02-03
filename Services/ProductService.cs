using Demo.Models;
using Demo.Repositories;

namespace Demo.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _repo;

    public ProductService(IProductRepository repo)
    {
        _repo = repo;
    }

    public Task<List<Product>> GetAllAsync()
        => _repo.GetAllAsync();

    public Task<Product?> GetByIdAsync(int id)
        => _repo.GetByIdAsync(id);

    public Task<Product> CreateAsync(Product product)
        => _repo.CreateAsync(product);

    public async Task<bool> UpdateAsync(int id, Product product)
    {
        product.Id = id;
        return await _repo.UpdateAsync(product);
    }

    public Task<bool> DeleteAsync(int id)
        => _repo.DeleteAsync(id);
}
