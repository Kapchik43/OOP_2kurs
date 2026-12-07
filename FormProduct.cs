using ComputerStoreApp.Models;
using ComputerStoreApp.Models.Enums;
using ComputerStoreApp.Repositories;
using System;
using System.Linq;
using System.Windows.Forms;

namespace ComputerStoreApp
{
    public partial class FormProduct : Form
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;
        private int? _id;

        public FormProduct(IProductRepository productRepository, ICategoryRepository categoryRepository)
        {
            InitializeComponent();
            _productRepository = productRepository ?? throw new ArgumentNullException(nameof(productRepository));
            _categoryRepository = categoryRepository ?? throw new ArgumentNullException(nameof(categoryRepository));

            LoadComboBoxes();

            buttonSave.Click += ButtonSave_Click;
            buttonCancel.Click += (s, e) => Close();
        }

        private void LoadComboBoxes()
        {
            var categories = _categoryRepository.ReadCategories().ToList();
            comboBoxCategory.DataSource = categories;
            comboBoxCategory.DisplayMember = "Name";
            comboBoxCategory.ValueMember = "Id";

            comboBoxProductType.DataSource = Enum.GetValues(typeof(ProductType))
                .Cast<ProductType>()
                .Where(t => t != ProductType.None)
                .ToList();
        }

        public void SetId(int id)
        {
            _id = id;
            var product = _productRepository.ReadProductById(id);
            if (product == null) return;

            textBoxName.Text = product.Name;
            comboBoxCategory.SelectedValue = product.CategoryId;
            numericUpDownPrice.Value = product.PurchasePrice;
            comboBoxProductType.SelectedItem = product.ProductType;
        }

        private void ButtonSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxName.Text))
            {
                MessageBox.Show("Введите наименование товара.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (comboBoxCategory.SelectedValue == null)
            {
                MessageBox.Show("Выберите категорию товара.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (numericUpDownPrice.Value <= 0)
            {
                MessageBox.Show("Закупочная цена должна быть больше нуля.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (comboBoxProductType.SelectedItem == null)
            {
                MessageBox.Show("Выберите тип товара.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                int categoryId = (int)comboBoxCategory.SelectedValue;
                var productType = (ProductType)comboBoxProductType.SelectedItem;

                var product = Product.Create(_id ?? 0, categoryId, textBoxName.Text, numericUpDownPrice.Value, productType);

                if (_id.HasValue)
                {
                    _productRepository.UpdateProduct(product);
                }
                else
                {
                    _productRepository.CreateProduct(product);
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка сохранения", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}