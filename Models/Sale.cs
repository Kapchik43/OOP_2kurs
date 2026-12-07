using System;
using System.Collections.Generic;

namespace ComputerStoreApp.Models
{
    public class Sale
    {
        public int Id { get; private set; }
        public DateTime SaleDate { get; private set; }
        public List<SaleProduct> SaleProducts { get; private set; }

        private Sale(int id, DateTime saleDate, List<SaleProduct> saleProducts)
        {
            Id = id;
            SaleDate = saleDate;
            SaleProducts = saleProducts;
        }

        public static Sale Create(int id, DateTime saleDate, List<SaleProduct> saleProducts)
        {
            if (saleDate == default)
            {
                throw new ArgumentException("Некорректная дата продажи.", nameof(saleDate));
            }

            if (saleProducts == null)
            {
                throw new ArgumentNullException(nameof(saleProducts), "Список проданных товаров не может быть null.");
            }

            if (saleProducts.Count == 0)
            {
                throw new ArgumentException("В продаже должен быть хотя бы один товар.", nameof(saleProducts));
            }

            return new Sale(id, saleDate, saleProducts);
        }
    }
}
