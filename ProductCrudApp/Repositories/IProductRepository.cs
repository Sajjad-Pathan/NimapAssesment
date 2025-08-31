using ProductCrudApp.Models;

namespace ProductCrudApp.Repositories
{
   
        public interface IProductRepository : IRepository<Product>
        {
        Task<IEnumerable<Product>> GetProductsWithCategoryAsync();
        Task<IEnumerable<Product>> GetPagedProductsWithCategoryAsync(int pageNumber, int pageSize);
        Task<int> GetProductsCountAsync();
    }
    
}
