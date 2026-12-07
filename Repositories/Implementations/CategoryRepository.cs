using ComputerStoreApp.Models;
using ComputerStoreApp.Models.Enums;
using System.Collections.Generic;

namespace ComputerStoreApp.Repositories.Implementations
{
    public class CategoryRepository : ICategoryRepository
    {
        public void CreateCategory(Category category) { }
        public void DeleteCategory(int id) { }
        public IEnumerable<Category> ReadCategories()
        {
            return new List<Category>();
        }
        public Category ReadCategoryById(int id)
        {
            return Category.Create(id, "Тестовая категория", TargetPurpose.Office);
        }
        public void UpdateCategory(Category category) { }
    }
}
