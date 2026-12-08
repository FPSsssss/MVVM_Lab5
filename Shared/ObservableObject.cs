using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Shared
{
    /// <summary>
    /// Базовый класс DTO с поддержкой уведомлений об изменении свойств.
    /// Реализация <see cref="INotifyPropertyChanged"/> находится именно в DTO,
    /// а не в доменных сущностях слоя Model.
    /// </summary>
    public abstract class ObservableObject : INotifyPropertyChanged
    {
        /// <summary>Событие изменения свойства DTO.</summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Уведомить представление об изменении свойства.
        /// </summary>
        /// <param name="propertyName">Имя изменённого свойства.</param>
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
    }
}
