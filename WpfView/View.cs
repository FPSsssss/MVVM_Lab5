using System.Windows;
using ViewModels;

namespace WpfView
{
    /// <summary>
    /// Базовый класс окна WPF. Содержит минимальную инфраструктуру:
    /// ViewManager создаёт окно и назначает ему DataContext (ViewModel).
    /// </summary>
    public abstract class View : Window
    {
        /// <summary>
        /// Привязать ViewModel к окну через DataContext.
        /// </summary>
        /// <param name="viewModel">ViewModel, для которого создано окно.</param>
        public void AttachViewModel(ViewModel viewModel)
        {
            DataContext = viewModel;
        }
    }
}
