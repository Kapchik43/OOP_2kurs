using ComputerStoreApp.Models;
using ComputerStoreApp.Models.Enums;
using System.Collections.Generic;

namespace ComputerStoreApp.Repositories.Implementations
{
    public class ProductRepository : IProductRepository
    {
        public void CreateProduct(Product product) { }
        public void DeleteProduct(int id) { }
        public Product ReadProductById(int id)
        {
            return Product.Create(id, 1, "Тестовый товар", 1000m, ProductType.Resale);
        }
        public IEnumerable<Product> ReadProducts()
        {
            return new List<Product>();
        }
        public void UpdateProduct(Product product) { }
    }
}
