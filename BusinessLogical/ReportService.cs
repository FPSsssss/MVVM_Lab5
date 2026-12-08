using Model;
using System.Collections.Generic;
using System.Linq;

namespace BusinessLogical
{
    /// <summary>
    /// Вспомогательный сервис построения отчётов по бутылкам воды.
    /// Принимает через конструктор <see cref="IRepository{T}"/>,
    /// реализуя принцип инверсии зависимостей (DIP).
    /// </summary>
    public class ReportService
    {
        /// <summary>
        /// Репозиторий, из которого читаются бутылки воды.
        /// </summary>
        private readonly IRepository<WaterBottle> repository;

        /// <summary>
        /// Создать сервис отчётов с указанным репозиторием.
        /// </summary>
        /// <param name="repository">
        /// Репозиторий <see cref="IRepository{T}"/> для сущности <see cref="WaterBottle"/>.
        /// </param>
        public ReportService(IRepository<WaterBottle> repository)
        {
            this.repository = repository;
        }

        /// <summary>
        /// Сгруппировать бутылки воды по бренду.
        /// </summary>
        /// <returns>
        /// Словарь, где ключ - бренд воды,
        /// значение - список бутылок этого бренда.
        /// Если бутылок нет, возвращается пустой словарь.
        /// </returns>
        public Dictionary<string, List<WaterBottle>> GroupByBrand()
        {
            return repository.ReadAll()
                .GroupBy(bottle => bottle.Brand)
                .ToDictionary(group => group.Key, group => group.ToList());
        }

        /// <summary>
        /// Рассчитать среднюю цену бутылок воды по брендам.
        /// </summary>
        /// <returns>
        /// Словарь, где ключ - бренд воды,
        /// значение - средняя цена бутылок этого бренда.
        /// Если бутылок нет, возвращается пустой словарь.
        /// </returns>
        public Dictionary<string, decimal> AveragePriceByBrand()
        {
            return repository.ReadAll()
                .GroupBy(bottle => bottle.Brand)
                .ToDictionary(group => group.Key, group => group.Average(bottle => bottle.Price));
        }
    }
}
