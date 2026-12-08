using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ViewModels
{
    /// <summary>
    /// Базовый класс ViewModel в архитектуре MVVM (ViewModel First).
    /// Не знает о конкретном окне: запрос на открытие дочернего
    /// ViewModel передаётся в <see cref="ViewModelManager"/>.
    /// </summary>
    public abstract class ViewModel : INotifyPropertyChanged
    {
        /// <summary>Событие изменения свойства ViewModel.</summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Запрошено открытие дочернего ViewModel (например, окна отчёта).
        /// Событие обрабатывает <see cref="ViewModelManager"/>.
        /// </summary>
        public event Action<ViewModel> ChildViewModelRequested;

        /// <summary>
        /// Уведомить View об изменении свойства.
        /// </summary>
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// Установить значение поля и уведомить об изменении, если значение изменилось.
        /// </summary>
        protected bool SetProperty<T>(
            ref T field,
            T value,
            [CallerMemberName] string propertyName = null)
        {
            if (Equals(field, value))
                return false;

            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        /// <summary>
        /// Попросить менеджер открыть дочернее окно для указанного ViewModel.
        /// </summary>
        protected void OpenChild(ViewModel viewModel)
        {
            ChildViewModelRequested?.Invoke(viewModel);
        }
    }
}
