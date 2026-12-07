using System;

namespace ComputerStoreApp.Models
{
    public class SaleProduct
    {
        public int Id { get; private set; }
        public int SaleId { get; private set; }
        public int ProductId { get; private set; }
        public int Count { get; private set; }
        public decimal SalePrice { get; private set; }

        private SaleProduct(int id, int saleId, int productId, int count, decimal salePrice)
        {
            Id = id;
            SaleId = saleId;
            ProductId = productId;
            Count = count;
            SalePrice = salePrice;
        }

        public static SaleProduct Create(int id, int saleId, int productId, int count, decimal salePrice)
        {
            if (productId <= 0)
            {
                throw new ArgumentException("Не выбран товар.", nameof(productId));
            }

            if (count <= 0)
            {
                throw new ArgumentException("Количество товара должно быть больше нуля.", nameof(count));
            }

            if (salePrice <= 0)
            {
                throw new ArgumentException("Цена продажи должна быть больше нуля.", nameof(salePrice));
            }

            return new SaleProduct(id, saleId, productId, count, salePrice);
        }
    }
}
