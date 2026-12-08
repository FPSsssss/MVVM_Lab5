using Model;
using System;
using System.Collections.Generic;

namespace BusinessLogical
{
    /// <summary>
    /// Интерфейс модели (Model + Business Logic), доступный Presenter'у.
    /// Presenter вызывает методы модели и реагирует на уведомления DataChanged,
    /// не зная, какая именно реализация <see cref="Logic"/> используется.
    /// </summary>
    public interface IModel
    {
        /// <summary>
        /// Событие изменения данных. Вызывается после добавления,
        /// удаления или изменения бутылки воды и передаёт представлению
        /// готовые строки данных.
        /// На него напрямую подписывается метод RedrawForm представления.
        /// </summary>
        event Action<IEnumerable<IEnumerable<object>>> DataChanged;

        /// <summary>
        /// Добавить бутылку воды, если бутылки с таким идентификатором ещё нет.
        /// </summary>
        /// <param name="id">Идентификатор бутылки.</param>
        /// <param name="name">Название бутылки.</param>
        /// <param name="brand">Бренд (производитель).</param>
        /// <param name="volume">Объём в литрах.</param>
        /// <param name="price">Цена в рублях.</param>
        /// <returns>
        /// true, если бутылка добавлена;
        /// false, если бутылка с таким <paramref name="id"/> уже существует.
        /// </returns>
        bool AddWaterBottle(int id, string name, string brand, decimal volume, decimal price);

        /// <summary>
        /// Получить список всех бутылок воды.
        /// </summary>
        /// <returns>
        /// Список бутылок; если бутылок нет - пустой список.
        /// </returns>
        List<WaterBottle> GetAll();

        /// <summary>
        /// Загрузить данные и передать их представлению через событие DataChanged.
        /// </summary>
        void LoadData();

        /// <summary>
        /// Удалить бутылку воды по идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор удаляемой бутылки.</param>
        /// <returns>
        /// true, если бутылка была удалена;
        /// false, если бутылки с таким <paramref name="id"/> не существует.
        /// </returns>
        bool DeleteWaterBottle(int id);

        /// <summary>
        /// Обновить данные существующей бутылки воды.
        /// </summary>
        /// <param name="id">Идентификатор изменяемой бутылки.</param>
        /// <param name="name">Новое название бутылки.</param>
        /// <param name="brand">Новый бренд (производитель).</param>
        /// <param name="volume">Новый объём в литрах.</param>
        /// <param name="price">Новая цена в рублях.</param>
        /// <returns>
        /// true, если бутылка была изменена;
        /// false, если бутылки с таким <paramref name="id"/> не существует.
        /// </returns>
        bool UpdateWaterBottle(int id, string name, string brand, decimal volume, decimal price);

        /// <summary>
        /// Сгруппировать бутылки воды по бренду.
        /// </summary>
        /// <returns>
        /// Словарь, где ключ - бренд воды,
        /// значение - список бутылок этого бренда.
        /// </returns>
        Dictionary<string, List<WaterBottle>> GroupByBrand();

        /// <summary>
        /// Рассчитать среднюю цену бутылок воды по брендам.
        /// </summary>
        /// <returns>
        /// Словарь, где ключ - бренд воды,
        /// значение - средняя цена бутылок этого бренда.
        /// </returns>
        Dictionary<string, decimal> AveragePriceByBrand();
    }
}
