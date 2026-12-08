using Shared;
using System.Collections.Generic;

namespace ViewModels
{
    /// <summary>
    /// ViewModel окна отчёта "Количество бутылок по брендам".
    /// </summary>
    public class BrandCountViewModel : ViewModel
    {
        /// <summary>Создать ViewModel отчёта.</summary>
        /// <param name="items">Готовые DTO строк отчёта.</param>
        public BrandCountViewModel(IReadOnlyList<BrandCountDto> items)
        {
            Items = items;
        }

        /// <summary>Строки отчёта.</summary>
        public IReadOnlyList<BrandCountDto> Items { get; }
    }
}
