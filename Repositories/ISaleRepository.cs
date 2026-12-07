using System.Collections.Generic;
using ComputerStoreApp.Models;

namespace ComputerStoreApp.Repositories
{
    public interface ISaleRepository
    {
        IEnumerable<Sale> ReadSales();
        Sale ReadSaleById(int id);
        void CreateSale(Sale sale);
    }
}
