using System;
using System.Collections.Generic;

namespace Shared
{
    /// <summary>
    /// Интерфейс представления (View) в архитектуре MVP.
    /// View пассивно отображает данные и сообщает события
    /// об действиях пользователя Presenter'у.
    /// </summary>
    public interface IView
    {
        /// <summary>
        /// Запрошено добавление бутылки воды.
        /// </summary>
        event EventHandler<WaterBottleInputEventArgs> AddWaterBottleRequested;

        /// <summary>
        /// Запрошено изменение бутылки воды.
        /// </summary>
        event EventHandler<WaterBottleInputEventArgs> UpdateWaterBottleRequested;

        /// <summary>
        /// Запрошено удаление бутылки воды по идентификатору.
        /// </summary>
        event EventHandler<WaterBottleIdEventArgs> DeleteWaterBottleRequested;

        /// <summary>
        /// Запрошен вывод списка бутылок воды.
        /// </summary>
        event EventHandler ShowWaterBottlesRequested;

        /// <summary>
        /// Запрошен отчёт о количестве бутылок по брендам.
        /// </summary>
        event EventHandler ShowBrandCountsRequested;

        /// <summary>
        /// Запрошен отчёт о средней цене по брендам.
        /// </summary>
        event EventHandler ShowAveragePricesRequested;

        /// <summary>
        /// Перерисовать представление данными, переданными моделью.
        /// На этот метод напрямую подписывается событие IModel.DataChanged.
        /// </summary>
        /// <param name="data">
        /// Строки данных: ID, название, бренд, объём, цена.
        /// </param>
        void RedrawForm(IEnumerable<IEnumerable<object>> data);

        /// <summary>
        /// Отобразить отчёт о количестве бутылок по брендам.
        /// </summary>
        /// <param name="items">Строки отчёта.</param>
        void ShowBrandCounts(IReadOnlyList<BrandCountDto> items);

        /// <summary>
        /// Отобразить отчёт о средней цене по брендам.
        /// </summary>
        /// <param name="items">Строки отчёта.</param>
        void ShowAveragePrices(IReadOnlyList<BrandAveragePriceDto> items);

        /// <summary>
        /// Вывести сообщение об ошибке.
        /// </summary>
        /// <param name="message">Текст ошибки.</param>
        void ShowError(string message);

        /// <summary>
        /// Вывести информационное сообщение.
        /// </summary>
        /// <param name="message">Текст сообщения.</param>
        void ShowInfo(string message);

        /// <summary>
        /// Очистить поля ввода данных бутылки.
        /// </summary>
        void ClearWaterBottleInput();
    }
}
