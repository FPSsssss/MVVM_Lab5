using Shared;
using System.Collections.Generic;

namespace ViewModels
{
    /// <summary>
    /// ViewModel окна отчёта "Средняя цена по брендам".
    /// </summary>
    public class AveragePriceViewModel : ViewModel
    {
        /// <summary>Создать ViewModel отчёта.</summary>
        /// <param name="items">Готовые DTO строк отчёта.</param>
        public AveragePriceViewModel(IReadOnlyList<BrandAveragePriceDto> items)
        {
            Items = items;
        }

        /// <summary>Строки отчёта.</summary>
        public IReadOnlyList<BrandAveragePriceDto> Items { get; }
    }
}
