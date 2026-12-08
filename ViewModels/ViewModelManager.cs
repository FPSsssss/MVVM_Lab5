using System;

namespace ViewModels
{
    /// <summary>
    /// Менеджер ViewModel в подходе ViewModel First.
    /// Показывает ViewModel через <see cref="IViewManager"/> и
    /// обрабатывает запросы ViewModel на открытие дочерних окон.
    /// </summary>
    public class ViewModelManager
    {
        private readonly IViewManager viewManager;

        /// <summary>
        /// Создать менеджер ViewModel.
        /// </summary>
        /// <param name="viewManager">Менеджер окон слоя View.</param>
        public ViewModelManager(IViewManager viewManager)
        {
            this.viewManager = viewManager ?? throw new ArgumentNullException(nameof(viewManager));
        }

        /// <summary>
        /// Показать ViewModel: ViewManager подберёт и создаст для него View.
        /// </summary>
        /// <param name="viewModel">ViewModel для показа.</param>
        public void Show(ViewModel viewModel)
        {
            if (viewModel == null)
                throw new ArgumentNullException(nameof(viewModel));

            viewModel.ChildViewModelRequested += OnChildViewModelRequested;
            viewManager.Show(viewModel);
        }

        private void OnChildViewModelRequested(ViewModel childViewModel)
        {
            Show(childViewModel);
        }
    }
}
