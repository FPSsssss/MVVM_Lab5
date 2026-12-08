using BusinessLogical;
using Model;
using Shared;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Presenter
{
    /// <summary>
    /// Presenter приложения для сущности "Бутылка воды".
    /// Связывает пассивный View и бизнес-логику: проверяет ввод,
    /// вызывает методы модели и передаёт результаты обратно во View.
    /// </summary>
    public class WaterBottlePresenter
    {
        private readonly IView view;
        private readonly IModel model;

        /// <summary>
        /// Создать Presenter и подписаться на события View и Model.
        /// </summary>
        /// <param name="view">Представление, которым управляет Presenter.</param>
        /// <param name="model">Бизнес-логика приложения.</param>
        public WaterBottlePresenter(IView view, IModel model)
        {
            this.view = view ?? throw new ArgumentNullException(nameof(view));
            this.model = model ?? throw new ArgumentNullException(nameof(model));

            model.DataChanged += view.RedrawForm;

            view.AddWaterBottleRequested += OnAddWaterBottleReq;
            view.UpdateWaterBottleRequested += OnUpdateWaterBottleReq;
            view.DeleteWaterBottleRequested += OnDeleteWaterBottleReq;
            view.ShowWaterBottlesRequested += OnShowWaterBottlesReq;
            view.ShowBrandCountsRequested += OnShowBrandCountsReq;
            view.ShowAveragePricesRequested += OnShowAvgPricesReq;
        }

        private void OnAddWaterBottleReq(object sender, WaterBottleInputEventArgs e)
        {
            if (!TryParseId(e.Id, out int id))
            {
                view.ShowError("ID должен быть целым положительным числом.");
                return;
            }

            string name = (e.Name ?? string.Empty).Trim();
            if (!IsValidText(name))
            {
                view.ShowError("Название должно содержать только буквы, цифры, пробелы, точку или дефис.");
                return;
            }

            string brand = (e.Brand ?? string.Empty).Trim();
            if (!IsValidText(brand))
            {
                view.ShowError("Бренд должен содержать только буквы, цифры, пробелы, точку или дефис.");
                return;
            }

            if (!TryParsePositiveDecimal(e.Volume, out decimal volume))
            {
                view.ShowError("Объём должен быть положительным числом (например, 0,5 или 1,5).");
                return;
            }

            if (!TryParsePositiveDecimal(e.Price, out decimal price))
            {
                view.ShowError("Цена должна быть положительным числом.");
                return;
            }

            if (!model.AddWaterBottle(id, name, brand, volume, price))
            {
                view.ShowError("Бутылка с таким ID уже существует.");
                return;
            }

            view.ShowInfo("Бутылка воды добавлена.");
            view.ClearWaterBottleInput();
        }

        private void OnUpdateWaterBottleReq(object sender, WaterBottleInputEventArgs e)
        {
            if (!TryParseId(e.Id, out int id))
            {
                view.ShowError("ID должен быть целым положительным числом.");
                return;
            }

            WaterBottle existing = model.GetAll().FirstOrDefault(bottle => bottle.ID == id);
            if (existing == null)
            {
                view.ShowError("Бутылка с таким ID не найдена.");
                return;
            }

            string name = string.IsNullOrWhiteSpace(e.Name)
                ? existing.Name
                : e.Name.Trim();

            if (!IsValidText(name))
            {
                view.ShowError("Название должно содержать только буквы, цифры, пробелы, точку или дефис.");
                return;
            }

            string brand = string.IsNullOrWhiteSpace(e.Brand)
                ? existing.Brand
                : e.Brand.Trim();

            if (!IsValidText(brand))
            {
                view.ShowError("Бренд должен содержать только буквы, цифры, пробелы, точку или дефис.");
                return;
            }

            decimal volume;
            if (string.IsNullOrWhiteSpace(e.Volume))
            {
                volume = existing.Volume;
            }
            else if (!TryParsePositiveDecimal(e.Volume, out volume))
            {
                view.ShowError("Объём должен быть положительным числом (например, 0,5 или 1,5).");
                return;
            }

            decimal price;
            if (string.IsNullOrWhiteSpace(e.Price))
            {
                price = existing.Price;
            }
            else if (!TryParsePositiveDecimal(e.Price, out price))
            {
                view.ShowError("Цена должна быть положительным числом.");
                return;
            }

            if (!model.UpdateWaterBottle(id, name, brand, volume, price))
            {
                view.ShowError("Бутылка с таким ID не найдена.");
                return;
            }

            view.ShowInfo("Данные бутылки обновлены.");
            view.ClearWaterBottleInput();
        }

        private void OnDeleteWaterBottleReq(object sender, WaterBottleIdEventArgs e)
        {
            if (!TryParseId(e.Id, out int id))
            {
                view.ShowError("ID должен быть целым положительным числом.");
                return;
            }

            if (!model.DeleteWaterBottle(id))
            {
                view.ShowError("Бутылка с таким ID не найдена.");
                return;
            }

            view.ShowInfo("Бутылка воды удалена.");
            view.ClearWaterBottleInput();
        }

        private void OnShowWaterBottlesReq(object sender, EventArgs e)
        {
            model.LoadData();
        }

        private void OnShowBrandCountsReq(object sender, EventArgs e)
        {
            List<BrandCountDto> items = model.GroupByBrand()
                .Select(pair => new BrandCountDto(pair.Key, pair.Value.Count))
                .OrderBy(item => item.Brand)
                .ToList();

            view.ShowBrandCounts(items);
        }

        private void OnShowAvgPricesReq(object sender, EventArgs e)
        {
            List<BrandAveragePriceDto> items = model.AveragePriceByBrand()
                .Select(pair => new BrandAveragePriceDto(pair.Key, pair.Value))
                .OrderBy(item => item.Brand)
                .ToList();

            view.ShowAveragePrices(items);
        }

        private static bool TryParseId(string value, out int id)
        {
            return int.TryParse(value, out id) && id > 0;
        }

        /// <summary>
        /// Разобрать положительное число. Поддерживаются и точка, и запятая
        /// в качестве десятичного разделителя.
        /// </summary>
        private static bool TryParsePositiveDecimal(string value, out decimal result)
        {
            result = 0m;
            if (string.IsNullOrWhiteSpace(value))
                return false;

            string normalized = value.Trim()
                .Replace(" ", string.Empty)
                .Replace(',', '.');

            return decimal.TryParse(
                       normalized,
                       NumberStyles.Number,
                       CultureInfo.InvariantCulture,
                       out result)
                   && result > 0;
        }

        /// <summary>
        /// Проверить текстовое поле (название или бренд).
        /// </summary>
        private static bool IsValidText(string value)
        {
            return !string.IsNullOrWhiteSpace(value)
                && value.All(c => char.IsLetterOrDigit(c)
                                  || c == ' '
                                  || c == '-'
                                  || c == '.'
                                  || c == '\'');
        }
    }
}
