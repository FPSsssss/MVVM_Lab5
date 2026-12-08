using System;
using System.Windows.Input;

namespace ViewModels
{
    /// <summary>
    /// Команда MVVM: инкапсулирует действие для привязки к кнопкам WPF.
    /// </summary>
    public class RelayCommand : ICommand
    {
        private readonly Action execute;
        private readonly Func<bool> canExecute;

        /// <summary>Создать команду без проверки доступности.</summary>
        /// <param name="execute">Действие команды.</param>
        public RelayCommand(Action execute)
            : this(execute, null)
        {
        }

        /// <summary>Создать команду с проверкой доступности.</summary>
        /// <param name="execute">Действие команды.</param>
        /// <param name="canExecute">Проверка доступности команды.</param>
        public RelayCommand(Action execute, Func<bool> canExecute)
        {
            this.execute = execute ?? throw new ArgumentNullException(nameof(execute));
            this.canExecute = canExecute;
        }

        /// <summary>Событие изменения доступности команды.</summary>
        public event EventHandler CanExecuteChanged;

        /// <summary>Можно ли выполнить команду.</summary>
        public bool CanExecute(object parameter)
        {
            return canExecute == null || canExecute();
        }

        /// <summary>Выполнить команду.</summary>
        public void Execute(object parameter)
        {
            execute();
        }

        /// <summary>Сообщить WPF, что доступность команды изменилась.</summary>
        public void RaiseCanExecuteChanged()
        {
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
