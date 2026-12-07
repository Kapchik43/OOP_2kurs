using System;
using System.Windows.Forms;
using Autofac;
using ComputerStoreApp.Repositories;
using ComputerStoreApp.Repositories.Implementations;

namespace ComputerStoreApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            IContainer container = CreateContainer();
            Application.Run(container.Resolve<FormMain>());
        }

        private static IContainer CreateContainer()
        {
            var builder = new ContainerBuilder();

            builder.RegisterType<CategoryRepository>().As<ICategoryRepository>().InstancePerDependency();
            builder.RegisterType<ProductRepository>().As<IProductRepository>().InstancePerDependency();
            builder.RegisterType<SaleRepository>().As<ISaleRepository>().InstancePerDependency();

            builder.RegisterType<FormMain>().AsSelf().InstancePerDependency();
            builder.RegisterType<FormCategories>().AsSelf().InstancePerDependency();
            builder.RegisterType<FormCategory>().AsSelf().InstancePerDependency();
            builder.RegisterType<FormProducts>().AsSelf().InstancePerDependency();
            builder.RegisterType<FormProduct>().AsSelf().InstancePerDependency();
            builder.RegisterType<FormSales>().AsSelf().InstancePerDependency();
            builder.RegisterType<FormSale>().AsSelf().InstancePerDependency();

            return builder.Build();
        }
    }
}