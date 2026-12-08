using Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BusinessLogical
{
    /// <summary>
    /// Класс-модель с бизнес-логикой приложения.
    /// Реализует <see cref="IModel"/>: работает с репозиторием
    /// <see cref="IRepository{T}"/> и делегирует построение отчётов
    /// сервису <see cref="ReportService"/>.
    /// </summary>
    public class Logic : IModel
    {
        /// <summary>
        /// Событие уведомления об изменении данных.
        /// Передаёт представлению готовые строки данных.
        /// </summary>
        public event Action<IEnumerable<IEnumerable<object>>> DataChanged;

        /// <summary>Репозиторий для работы с бутылками воды.</summary>
        private readonly IRepository<WaterBottle> repository;

        /// <summary>Сервис построения отчётов.</summary>
        private readonly ReportService reports;

        /// <summary>
        /// Создать экземпляр бизнес-логики с указанными зависимостями.
        /// </summary>
        /// <param name="repository">
        /// Репозиторий <see cref="IRepository{T}"/> для сущности <see cref="WaterBottle"/>.
        /// </param>
        /// <param name="reports">
        /// Сервис построения отчётов по бутылкам воды.
        /// </param>
        public Logic(IRepository<WaterBottle> repository, ReportService reports)
        {
            this.repository = repository;
            this.reports = reports;
        }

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
        public bool AddWaterBottle(int id, string name, string brand, decimal volume, decimal price)
        {
            if (repository.ReadById(id) != null)
                return false;

            var bottle = new WaterBottle
            {
                ID = id,
                Name = name,
                Brand = brand,
                Volume = volume,
                Price = price
            };
            repository.Add(bottle);
            RaiseDataChanged();
            return true;
        }

        /// <summary>
        /// Получить список всех бутылок воды.
        /// </summary>
        /// <returns>
        /// Список бутылок; если бутылок нет - пустой список.
        /// </returns>
        public List<WaterBottle> GetAll()
        {
            return repository.ReadAll().ToList();
        }

        /// <summary>
        /// Загрузить данные и передать их представлению через событие DataChanged.
        /// </summary>
        public void LoadData()
        {
            RaiseDataChanged();
        }

        /// <summary>
        /// Удалить бутылку воды по идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор удаляемой бутылки.</param>
        /// <returns>
        /// true, если бутылка была удалена;
        /// false, если бутылки с таким <paramref name="id"/> не существует.
        /// </returns>
        public bool DeleteWaterBottle(int id)
        {
            var bottle = repository.ReadById(id);
            if (bottle == null) return false;

            repository.Delete(id);
            RaiseDataChanged();
            return true;
        }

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
        public bool UpdateWaterBottle(int id, string name, string brand, decimal volume, decimal price)
        {
            var bottle = repository.ReadById(id);
            if (bottle == null) return false;

            bottle.Name = name;
            bottle.Brand = brand;
            bottle.Volume = volume;
            bottle.Price = price;
            repository.Update(bottle);
            RaiseDataChanged();
            return true;
        }

        /// <summary>
        /// Уведомить подписчиков (Presenter/View) об изменении данных,
        /// передав им готовые строки для отображения.
        /// </summary>
        private void RaiseDataChanged()
        {
            DataChanged?.Invoke(BuildRows());
        }

        /// <summary>
        /// Упаковать сущности в строки данных для представления:
        /// ID, название, бренд, объём, цена.
        /// </summary>
        private IEnumerable<IEnumerable<object>> BuildRows()
        {
            var rows = new List<IEnumerable<object>>();

            foreach (var bottle in repository.ReadAll().OrderBy(bottle => bottle.ID))
            {
                rows.Add(new object[]
                {
                    bottle.ID,
                    bottle.Name,
                    bottle.Brand,
                    bottle.Volume,
                    bottle.Price
                });
            }

            return rows;
        }

        /// <summary>
        /// Отчёт о количестве бутылок воды по брендам.
        /// Строится в <see cref="ReportService"/>.
        /// </summary>
        /// <returns>
        /// Словарь, где ключ - бренд воды,
        /// значение - список бутылок этого бренда.
        /// </returns>
        public Dictionary<string, List<WaterBottle>> GroupByBrand()
        {
            return reports.GroupByBrand();
        }

        /// <summary>
        /// Отчёт о средней цене бутылок воды по брендам.
        /// Строится в <see cref="ReportService"/>.
        /// </summary>
        /// <returns>
        /// Словарь, где ключ - бренд воды,
        /// значение - средняя цена бутылок этого бренда.
        /// </returns>
        public Dictionary<string, decimal> AveragePriceByBrand()
        {
            return reports.AveragePriceByBrand();
        }
    }
}
