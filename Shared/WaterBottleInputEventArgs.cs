using System;

namespace Shared
{
    /// <summary>
    /// Аргументы события ввода данных бутылки воды.
    /// Значения передаются строками, чтобы проверку корректности
    /// выполнял Presenter, а View оставался пассивным.
    /// </summary>
    public class WaterBottleInputEventArgs : EventArgs
    {
        /// <summary>Создать аргументы события с данными бутылки.</summary>
        /// <param name="id">Идентификатор бутылки.</param>
        /// <param name="name">Название бутылки.</param>
        /// <param name="brand">Бренд (производитель).</param>
        /// <param name="volume">Объём бутылки в литрах.</param>
        /// <param name="price">Цена бутылки в рублях.</param>
        public WaterBottleInputEventArgs(
            string id,
            string name,
            string brand,
            string volume,
            string price)
        {
            Id = id ?? string.Empty;
            Name = name ?? string.Empty;
            Brand = brand ?? string.Empty;
            Volume = volume ?? string.Empty;
            Price = price ?? string.Empty;
        }

        /// <summary>Идентификатор бутылки.</summary>
        public string Id { get; }

        /// <summary>Название бутылки.</summary>
        public string Name { get; }

        /// <summary>Бренд (производитель).</summary>
        public string Brand { get; }

        /// <summary>Объём бутылки в литрах.</summary>
        public string Volume { get; }

        /// <summary>Цена бутылки в рублях.</summary>
        public string Price { get; }
    }
}
