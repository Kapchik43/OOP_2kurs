using System;
using System.Linq;
using System.Windows.Forms;
using Autofac;
using ComputerStoreApp.Repositories;

namespace ComputerStoreApp
{
    public partial class FormCategories : Form
    {
        private readonly IComponentContext _context;
        private readonly ICategoryRepository _categoryRepository;

        public FormCategories(IComponentContext context, ICategoryRepository categoryRepository)
        {
            InitializeComponent();
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _categoryRepository = categoryRepository ?? throw new ArgumentNullException(nameof(categoryRepository));

            Load += (s, e) => LoadList();
            buttonAdd.Click += ButtonAdd_Click;
            buttonEdit.Click += ButtonEdit_Click;
            buttonDelete.Click += ButtonDelete_Click;
        }

        private void LoadList()
        {
            dataGridViewData.DataSource = _categoryRepository.ReadCategories().ToList();
        }

        private void ButtonAdd_Click(object sender, EventArgs e)
        {
            try
            {
                _context.Resolve<FormCategory>().ShowDialog();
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
                MessageBox.Show("Выберите категорию для редактирования.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var form = _context.Resolve<FormCategory>();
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
                MessageBox.Show("Выберите категорию для удаления.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Удалить выбранную категорию?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _categoryRepository.DeleteCategory(id);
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