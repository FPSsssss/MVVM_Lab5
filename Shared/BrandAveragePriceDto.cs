namespace Shared
{
    /// <summary>
    /// DTO строки отчёта: средняя цена бутылок указанного бренда.
    /// </summary>
    public class BrandAveragePriceDto : ObservableObject
    {
        private string brand = string.Empty;
        private decimal averagePrice;

        /// <summary>Создать пустую строку отчёта.</summary>
        public BrandAveragePriceDto()
        {
        }

        /// <summary>Создать строку отчёта.</summary>
        /// <param name="brand">Бренд воды.</param>
        /// <param name="averagePrice">Средняя цена бутылок бренда.</param>
        public BrandAveragePriceDto(string brand, decimal averagePrice)
        {
            this.brand = brand ?? string.Empty;
            this.averagePrice = averagePrice;
        }

        /// <summary>Бренд воды.</summary>
        public string Brand
        {
            get { return brand; }
            set { SetProperty(ref brand, value ?? string.Empty); }
        }

        /// <summary>Средняя цена бутылок данного бренда.</summary>
        public decimal AveragePrice
        {
            get { return averagePrice; }
            set { SetProperty(ref averagePrice, value); }
        }
    }
}
