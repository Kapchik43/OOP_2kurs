using System;
using System.Windows.Forms;
using Autofac;

namespace ComputerStoreApp
{
    public partial class FormMain : Form
    {
        private readonly IComponentContext _context;

        public FormMain(IComponentContext context)
        {
            InitializeComponent();
            _context = context ?? throw new ArgumentNullException(nameof(context));

            menuItemCategories.Click += (s, e) => _context.Resolve<FormCategories>().ShowDialog();
            menuItemProducts.Click += (s, e) => _context.Resolve<FormProducts>().ShowDialog();
            menuItemSales.Click += (s, e) => _context.Resolve<FormSales>().ShowDialog();
        }
    }
}