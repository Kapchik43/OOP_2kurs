using System;
using ComputerStoreApp.Models.Enums;

namespace ComputerStoreApp.Models
{
    public class Product
    {
        public int Id { get; private set; }
        public int CategoryId { get; private set; }
        public string Name { get; private set; }
        public decimal PurchasePrice { get; private set; }
        public ProductType ProductType { get; private set; }

        private Product(int id, int categoryId, string name, decimal purchasePrice, ProductType productType)
        {
            Id = id;
            CategoryId = categoryId;
            Name = name;
            PurchasePrice = purchasePrice;
            ProductType = productType;
        }

        public static Product Create(int id, int categoryId, string name, decimal purchasePrice, ProductType productType)
        {
            if (categoryId <= 0)
            {
                throw new ArgumentException("Некорректный идентификатор категории.", nameof(categoryId));
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentNullException(nameof(name), "Наименование товара не может быть пустым.");
            }

            if (purchasePrice <= 0)
            {
                throw new ArgumentException("Закупочная цена должна быть больше нуля.", nameof(purchasePrice));
            }

            if (productType == ProductType.None)
            {
                throw new ArgumentException("Необходимо указать тип товара (собранный или перепродажа).", nameof(productType));
            }

            return new Product(id, categoryId, name.Trim(), purchasePrice, productType);
        }
    }
}
