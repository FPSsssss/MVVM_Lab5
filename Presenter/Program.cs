using BusinessLogical;
using Ninject;
using System;
using System.Windows;
using ViewModels;
using WpfView;

namespace Presenter
{
    /// <summary>
    /// Точка входа приложения. Реализует подход ViewModel First:
    /// сначала создаётся ViewModel, затем для него через ViewManager
    /// создаётся соответствующее окно WPF.
    /// </summary>
    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            IKernel kernel = new StandardKernel(new DapperConfigModule());
            IModel model = kernel.Get<IModel>();

            var viewManager = new ViewManager();
            viewManager.Register<WaterBottleViewModel, MainWindow>(() => new MainWindow());
            viewManager.Register<BrandCountViewModel, BrandCountWindow>(() => new BrandCountWindow());
            viewManager.Register<AveragePriceViewModel, AveragePriceWindow>(() => new AveragePriceWindow());

            var viewModelManager = new ViewModelManager(viewManager);
            var mainViewModel = new WaterBottleViewModel(model);

            Application application = new Application
            {
                ShutdownMode = ShutdownMode.OnMainWindowClose
            };

            application.Startup += (sender, eventArgs) => viewModelManager.Show(mainViewModel);
            application.Run();
        }
    }
}
