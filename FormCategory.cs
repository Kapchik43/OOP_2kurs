using ComputerStoreApp.Models;
using ComputerStoreApp.Models.Enums;
using ComputerStoreApp.Repositories;
using System;
using System.Windows.Forms;

namespace ComputerStoreApp
{
    public partial class FormCategory : Form
    {
        private readonly ICategoryRepository _categoryRepository;
        private int? _id;

        public FormCategory(ICategoryRepository categoryRepository)
        {
            InitializeComponent();
            _categoryRepository = categoryRepository ?? throw new ArgumentNullException(nameof(categoryRepository));

            LoadPurposes();

            buttonSave.Click += ButtonSave_Click;
            buttonCancel.Click += (s, e) => Close();
        }

        private void LoadPurposes()
        {
            checkedListBoxPurpose.Items.Clear();
            foreach (TargetPurpose purpose in Enum.GetValues(typeof(TargetPurpose)))
            {
                if (purpose != TargetPurpose.None)
                {
                    checkedListBoxPurpose.Items.Add(purpose);
                }
            }
        }

        public void SetId(int id)
        {
            _id = id;
            var category = _categoryRepository.ReadCategoryById(id);
            if (category == null) return;

            textBoxName.Text = category.Name;
            for (int i = 0; i < checkedListBoxPurpose.Items.Count; i++)
            {
                var item = (TargetPurpose)checkedListBoxPurpose.Items[i];
                checkedListBoxPurpose.SetItemChecked(i, category.TargetPurpose.HasFlag(item));
            }
        }

        private void ButtonSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxName.Text))
            {
                MessageBox.Show("Заполните название категории.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            TargetPurpose selectedPurpose = TargetPurpose.None;
            foreach (TargetPurpose item in checkedListBoxPurpose.CheckedItems)
            {
                selectedPurpose |= item;
            }

            if (selectedPurpose == TargetPurpose.None)
            {
                MessageBox.Show("Выберите хотя бы одно назначение категории.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                var category = Category.Create(_id ?? 0, textBoxName.Text, selectedPurpose);

                if (_id.HasValue)
                {
                    _categoryRepository.UpdateCategory(category);
                }
                else
                {
                    _categoryRepository.CreateCategory(category);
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