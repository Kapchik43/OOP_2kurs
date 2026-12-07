using System;
using ComputerStoreApp.Models.Enums;

namespace ComputerStoreApp.Models
{
    public class Category
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public TargetPurpose TargetPurpose { get; private set; }
        private Category(int id, string name, TargetPurpose targetPurpose)
        {
            Id = id;
            Name = name;
            TargetPurpose = targetPurpose;
        }

        public static Category Create(int id, string name, TargetPurpose targetPurpose)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentNullException(nameof(name), "Название категории не может быть пустым.");
            }

            if (targetPurpose == TargetPurpose.None)
            {
                throw new ArgumentException("Необходимо выбрать хотя бы одно назначение категории.", nameof(targetPurpose));
            }

            return new Category(id, name.Trim(), targetPurpose);
        }
    }
}
