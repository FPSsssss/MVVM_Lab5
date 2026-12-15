using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using ViewModels;

namespace WpfView
{
    /// <summary>
    /// Менеджер окон слоя View. Хранит соответствие
    /// "ViewModel -> View", создаёт и показывает окна по зарегистрированным
    /// фабрикам, а также сам открывает дочерние окна по запросу ViewModel.
    /// Реализация не использует рефлексию и приведение типов:
    /// фабрики и проверки типов регистрируются явно.
    /// </summary>
    public class ViewManager : IViewManager
    {
        private readonly Dictionary<ViewModel, View> views =
            new Dictionary<ViewModel, View>();

        private readonly List<ViewRegistration> registrations =
            new List<ViewRegistration>();

        /// <summary>
        /// Зарегистрировать фабрику окна для типа ViewModel.
        /// </summary>
        /// <typeparam name="TViewModel">Тип ViewModel.</typeparam>
        /// <typeparam name="TView">Тип окна.</typeparam>
        /// <param name="factory">Фабрика создания окна.</param>
        public void Register<TViewModel, TView>(Func<TView> factory)
            where TViewModel : ViewModel
            where TView : View
        {
            if (factory == null)
                throw new ArgumentNullException(nameof(factory));

            registrations.Add(new ViewRegistration(
                viewModel => viewModel is TViewModel,
                () => factory()));
        }

        /// <summary>
        /// Показать окно для указанного ViewModel.
        /// Менеджер сам создаёт View, назначает ему DataContext
        /// и подписывается на запросы открытия дочерних окон.
        /// </summary>
        /// <param name="viewModel">ViewModel, для которого создаётся View.</param>
        public void Show(ViewModel viewModel)
        {
            if (viewModel == null)
                throw new ArgumentNullException(nameof(viewModel));

            if (views.TryGetValue(viewModel, out View existingView))
            {
                if (existingView.IsVisible)
                {
                    existingView.Activate();
                    return;
                }

                views.Remove(viewModel);
            }

            ViewRegistration registration = registrations
                .FirstOrDefault(item => item.Matches(viewModel));

            if (registration == null)
                throw new InvalidOperationException(
                    "Для указанного ViewModel не зарегистрировано окно.");

            View view = registration.Create();
            view.AttachViewModel(viewModel);

            // Первое показанное окно становится главным.
            if (Application.Current != null && Application.Current.MainWindow == null)
                Application.Current.MainWindow = view;
            else if (Application.Current != null &&
                     Application.Current.MainWindow != null &&
                     !ReferenceEquals(Application.Current.MainWindow, view))
                view.Owner = Application.Current.MainWindow;

            views[viewModel] = view;

            // ViewManager сам открывает дочерние окна по запросу ViewModel.
            viewModel.ChildViewModelRequested += Show;

            view.Closed += (sender, args) =>
            {
                viewModel.ChildViewModelRequested -= Show;
                if (views.TryGetValue(viewModel, out View registered) &&
                    ReferenceEquals(registered, view))
                    views.Remove(viewModel);
            };

            view.Show();
        }

        /// <summary>
        /// Описание регистрации: проверка типа ViewModel и фабрика окна.
        /// </summary>
        private sealed class ViewRegistration
        {
            public ViewRegistration(Func<ViewModel, bool> matches, Func<View> create)
            {
                Matches = matches;
                Create = create;
            }

            public Func<ViewModel, bool> Matches { get; }

            public Func<View> Create { get; }
        }
    }
}
