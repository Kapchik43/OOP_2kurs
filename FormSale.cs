using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using ComputerStoreApp.Models;
using ComputerStoreApp.Repositories;

namespace ComputerStoreApp
{
    public partial class FormSale : Form
    {
        private readonly ISaleRepository _saleRepository;
        private readonly IProductRepository _productRepository;
        private readonly List<SaleProduct> _saleProducts = new List<SaleProduct>();

        public FormSale(ISaleRepository saleRepository, IProductRepository productRepository)
        {
            InitializeComponent();
            _saleRepository = saleRepository ?? throw new ArgumentNullException(nameof(saleRepository));
            _productRepository = productRepository ?? throw new ArgumentNullException(nameof(productRepository));

            LoadProducts();

            buttonAddProduct.Click += ButtonAddProduct_Click;
            buttonSave.Click += ButtonSave_Click;
            buttonCancel.Click += (s, e) => Close();
        }

        private void LoadProducts()
        {
            var products = _productRepository.ReadProducts().ToList();
            comboBoxProduct.DataSource = products;
            comboBoxProduct.DisplayMember = "Name";
            comboBoxProduct.ValueMember = "Id";
        }

        private void RefreshGrid()
        {
            dataGridViewSaleProducts.DataSource = null;
            dataGridViewSaleProducts.DataSource = _saleProducts;
        }

        private void ButtonAddProduct_Click(object sender, EventArgs e)
        {
            if (comboBoxProduct.SelectedValue == null)
            {
                MessageBox.Show("Выберите товар.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (numericUpDownCount.Value <= 0)
            {
                MessageBox.Show("Количество должно быть больше нуля.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (numericUpDownSalePrice.Value <= 0)
            {
                MessageBox.Show("Цена продажи должна быть больше нуля.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                int productId = (int)comboBoxProduct.SelectedValue;
                int count = (int)numericUpDownCount.Value;
                decimal salePrice = numericUpDownSalePrice.Value;

                var item = SaleProduct.Create(0, 0, productId, count, salePrice);
                _saleProducts.Add(item);
                RefreshGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка добавления товара", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ButtonSave_Click(object sender, EventArgs e)
        {
            if (_saleProducts.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы один товар в продажу.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                var sale = Sale.Create(0, dateTimePickerSaleDate.Value, _saleProducts);
                _saleRepository.CreateSale(sale);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка сохранения продажи", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}