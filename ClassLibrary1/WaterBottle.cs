using System;

namespace Model
{
    /// <summary>
    /// Базовый интерфейс доменной сущности.
    /// Гарантирует наличие уникального идентификатора <see cref="ID"/>.
    /// </summary>
    public interface IDomainObject
    {
        int ID { get; set; }
    }

    /// <summary>
    /// Доменная сущность "Бутылка воды".
    /// </summary>
    public class WaterBottle : IDomainObject
    {
        /// <summary>Уникальный идентификатор бутылки.</summary>
        public int ID { get; set; }

        /// <summary>Название бутылки воды.</summary>
        public string Name { get; set; }

        /// <summary>Бренд (производитель) воды.</summary>
        public string Brand { get; set; }

        /// <summary>Объём бутылки в литрах.</summary>
        public decimal Volume { get; set; }

        /// <summary>Цена бутылки в рублях.</summary>
        public decimal Price { get; set; }
    }
}
