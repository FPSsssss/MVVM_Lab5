namespace Shared
{
    /// <summary>
    /// DTO строки отчёта: количество бутылок воды указанного бренда.
    /// </summary>
    public class BrandCountDto : ObservableObject
    {
        private string brand = string.Empty;
        private int count;

        /// <summary>Создать пустую строку отчёта.</summary>
        public BrandCountDto()
        {
        }

        /// <summary>Создать строку отчёта.</summary>
        /// <param name="brand">Бренд воды.</param>
        /// <param name="count">Количество бутылок.</param>
        public BrandCountDto(string brand, int count)
        {
            this.brand = brand ?? string.Empty;
            this.count = count;
        }

        /// <summary>Бренд воды.</summary>
        public string Brand
        {
            get { return brand; }
            set { SetProperty(ref brand, value ?? string.Empty); }
        }

        /// <summary>Количество бутылок данного бренда.</summary>
        public int Count
        {
            get { return count; }
            set { SetProperty(ref count, value); }
        }
    }
}
