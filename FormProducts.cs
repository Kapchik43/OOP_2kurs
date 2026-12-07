using System;
using System.Linq;
using System.Windows.Forms;
using Autofac;
using ComputerStoreApp.Repositories;

namespace ComputerStoreApp
{
    public partial class FormProducts : Form
    {
        private readonly IComponentContext _context;
        private readonly IProductRepository _productRepository;

        public FormProducts(IComponentContext context, IProductRepository productRepository)
        {
            InitializeComponent();
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _productRepository = productRepository ?? throw new ArgumentNullException(nameof(productRepository));

            Load += (s, e) => LoadList();
            buttonAdd.Click += ButtonAdd_Click;
            buttonEdit.Click += ButtonEdit_Click;
            buttonDelete.Click += ButtonDelete_Click;
        }

        private void LoadList()
        {
            dataGridViewData.DataSource = _productRepository.ReadProducts().ToList();
        }

        private void ButtonAdd_Click(object sender, EventArgs e)
        {
            try
            {
                _context.Resolve<FormProduct>().ShowDialog();
                LoadList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при добавлении", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ButtonEdit_Click(object sender, EventArgs e)
        {
            if (!TryGetSelectedId(out int id))
            {
                MessageBox.Show("Выберите товар для редактирования.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var form = _context.Resolve<FormProduct>();
                form.SetId(id);
                form.ShowDialog();
                LoadList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при редактировании", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ButtonDelete_Click(object sender, EventArgs e)
        {
            if (!TryGetSelectedId(out int id))
            {
                MessageBox.Show("Выберите товар для удаления.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Удалить выбранный товар?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _productRepository.DeleteProduct(id);
                LoadList();
            }
        }

        private bool TryGetSelectedId(out int id)
        {
            id = 0;
            if (dataGridViewData.SelectedRows.Count == 0)
            {
                return false;
            }

            var value = dataGridViewData.SelectedRows[0].Cells["Id"].Value;
            return value != null && int.TryParse(value.ToString(), out id);
        }
    }
}