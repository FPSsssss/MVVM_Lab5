namespace ViewModels
{
    /// <summary>
    /// Интерфейс менеджера окон слоя View.
    /// ViewModelManager работает с этим интерфейсом и не зависит
    /// от WPF-проекта напрямую.
    /// </summary>
    public interface IViewManager
    {
        /// <summary>
        /// Показать окно для указанного ViewModel.
        /// </summary>
        /// <param name="viewModel">ViewModel, для которого создаётся View.</param>
        void Show(ViewModel viewModel);
    }
}
