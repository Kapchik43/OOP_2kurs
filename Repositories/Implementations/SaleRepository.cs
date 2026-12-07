using System;
using System.Collections.Generic;
using ComputerStoreApp.Models;

namespace ComputerStoreApp.Repositories.Implementations
{
    public class SaleRepository : ISaleRepository
    {
        public void CreateSale(Sale sale) { }
        public Sale ReadSaleById(int id)
        {
            var dummyItems = new List<SaleProduct>
            {
                SaleProduct.Create(1, id, 1, 1, 1500m)
            };
            return Sale.Create(id, DateTime.Now, dummyItems);
        }
        public IEnumerable<Sale> ReadSales()
        {
            return new List<Sale>();
        }
    }
}
