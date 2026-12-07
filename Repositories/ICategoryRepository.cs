using System.Collections.Generic;
using ComputerStoreApp.Models;

namespace ComputerStoreApp.Repositories
{
    public interface ICategoryRepository
    {
        IEnumerable<Category> ReadCategories();
        Category ReadCategoryById(int id);
        void CreateCategory(Category category);
        void UpdateCategory(Category category);
        void DeleteCategory(int id);
    }
}
