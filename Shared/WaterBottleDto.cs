namespace Shared
{
    /// <summary>
    /// DTO бутылки воды для обмена данными между ViewModel и View.
    /// Уведомления об изменении свойств реализованы в DTO,
    /// доменная сущность <c>Model.WaterBottle</c> остаётся простой.
    /// </summary>
    public class WaterBottleDto : ObservableObject
    {
        private int id;
        private string name = string.Empty;
        private string brand = string.Empty;
        private decimal volume;
        private decimal price;

        /// <summary>Идентификатор бутылки.</summary>
        public int ID
        {
            get { return id; }
            set { SetProperty(ref id, value); }
        }

        /// <summary>Название бутылки.</summary>
        public string Name
        {
            get { return name; }
            set { SetProperty(ref name, value ?? string.Empty); }
        }

        /// <summary>Бренд (производитель).</summary>
        public string Brand
        {
            get { return brand; }
            set { SetProperty(ref brand, value ?? string.Empty); }
        }

        /// <summary>Объём бутылки в литрах.</summary>
        public decimal Volume
        {
            get { return volume; }
            set { SetProperty(ref volume, value); }
        }

        /// <summary>Цена бутылки в рублях.</summary>
        public decimal Price
        {
            get { return price; }
            set { SetProperty(ref price, value); }
        }
    }
}
