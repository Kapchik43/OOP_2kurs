using System;
using System.Linq;
using System.Windows.Forms;
using Autofac;
using ComputerStoreApp.Repositories;

namespace ComputerStoreApp
{
    public partial class FormSales : Form
    {
        private readonly IComponentContext _context;
        private readonly ISaleRepository _saleRepository;

        public FormSales(IComponentContext context, ISaleRepository saleRepository)
        {
            InitializeComponent();
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _saleRepository = saleRepository ?? throw new ArgumentNullException(nameof(saleRepository));

            Load += (s, e) => LoadList();
            buttonAdd.Click += ButtonAdd_Click;
        }

        private void LoadList()
        {
            dataGridViewSales.DataSource = _saleRepository.ReadSales().ToList();
        }

        private void ButtonAdd_Click(object sender, EventArgs e)
        {
            try
            {
                _context.Resolve<FormSale>().ShowDialog();
                LoadList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при добавлении продажи", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}