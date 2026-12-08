using BusinessLogical;
using Model;
using Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;

namespace ViewModels
{
    /// <summary>
    /// ViewModel главного окна приложения.
    /// Работает с бизнес-логикой через <see cref="IModel"/>,
    /// а с представлением — только через DTO и <see cref="BindingList{T}"/>.
    /// </summary>
    public class WaterBottleViewModel : ViewModel
    {
        private readonly IModel model;

        private WaterBottleDto selectedBottle;
        private string idText = string.Empty;
        private string nameText = string.Empty;
        private string brandText = string.Empty;
        private string volumeText = string.Empty;
        private string priceText = string.Empty;
        private string statusMessage = string.Empty;

        /// <summary>Создать ViewModel главного окна.</summary>
        /// <param name="model">Бизнес-логика приложения.</param>
        public WaterBottleViewModel(IModel model)
        {
            this.model = model ?? throw new ArgumentNullException(nameof(model));

            WaterBottles = new BindingList<WaterBottleDto>();

            AddCommand = new RelayCommand(AddWaterBottle);
            UpdateCommand = new RelayCommand(UpdateWaterBottle);
            DeleteCommand = new RelayCommand(DeleteWaterBottle);
            RefreshCommand = new RelayCommand(Refresh);
            ShowBrandCountsCommand = new RelayCommand(ShowBrandCounts);
            ShowAveragePricesCommand = new RelayCommand(ShowAveragePrices);

            Reload();
            StatusMessage = "Загружено бутылок: " + WaterBottles.Count + ".";
        }

        /// <summary>Коллекция DTO бутылок для таблицы.</summary>
        public BindingList<WaterBottleDto> WaterBottles { get; }

        /// <summary>Выбранная в таблице бутылка.</summary>
        public WaterBottleDto SelectedBottle
        {
            get { return selectedBottle; }
            set
            {
                if (SetProperty(ref selectedBottle, value))
                    FillInputFromSelected();
            }
        }

        /// <summary>Введённый идентификатор.</summary>
        public string IdText
        {
            get { return idText; }
            set { SetProperty(ref idText, value ?? string.Empty); }
        }

        /// <summary>Введённое название.</summary>
        public string NameText
        {
            get { return nameText; }
            set { SetProperty(ref nameText, value ?? string.Empty); }
        }

        /// <summary>Введённый бренд.</summary>
        public string BrandText
        {
            get { return brandText; }
            set { SetProperty(ref brandText, value ?? string.Empty); }
        }

        /// <summary>Введённый объём.</summary>
        public string VolumeText
        {
            get { return volumeText; }
            set { SetProperty(ref volumeText, value ?? string.Empty); }
        }

        /// <summary>Введённая цена.</summary>
        public string PriceText
        {
            get { return priceText; }
            set { SetProperty(ref priceText, value ?? string.Empty); }
        }

        /// <summary>Сообщение о результате операции.</summary>
        public string StatusMessage
        {
            get { return statusMessage; }
            set { SetProperty(ref statusMessage, value ?? string.Empty); }
        }

        /// <summary>Команда добавления бутылки.</summary>
        public RelayCommand AddCommand { get; }

        /// <summary>Команда изменения бутылки.</summary>
        public RelayCommand UpdateCommand { get; }

        /// <summary>Команда удаления бутылки.</summary>
        public RelayCommand DeleteCommand { get; }

        /// <summary>Команда обновления списка.</summary>
        public RelayCommand RefreshCommand { get; }

        /// <summary>Команда открытия отчёта о количестве по брендам.</summary>
        public RelayCommand ShowBrandCountsCommand { get; }

        /// <summary>Команда открытия отчёта о средней цене по брендам.</summary>
        public RelayCommand ShowAveragePricesCommand { get; }

        private void AddWaterBottle()
        {
            if (!TryReadInput(
                    out int id,
                    out string name,
                    out string brand,
                    out decimal volume,
                    out decimal price))
            {
                return;
            }

            if (!model.AddWaterBottle(id, name, brand, volume, price))
            {
                StatusMessage = "Бутылка с таким ID уже существует.";
                return;
            }

            StatusMessage = "Бутылка воды добавлена.";
            Reload();
            SelectedBottle = WaterBottles.FirstOrDefault(bottle => bottle.ID == id);
            if (SelectedBottle == null)
                ClearInput();
        }

        private void UpdateWaterBottle()
        {
            if (!TryParseId(IdText, out int id))
            {
                StatusMessage = "ID должен быть целым положительным числом.";
                return;
            }

            WaterBottleDto existing = WaterBottles.FirstOrDefault(bottle => bottle.ID == id);
            if (existing == null)
            {
                StatusMessage = "Бутылка с таким ID не найдена.";
                return;
            }

            string name = string.IsNullOrWhiteSpace(NameText)
                ? existing.Name
                : NameText.Trim();

            if (!IsValidText(name))
            {
                StatusMessage = "Название должно содержать только буквы, цифры, пробелы, точку или дефис.";
                return;
            }

            string brand = string.IsNullOrWhiteSpace(BrandText)
                ? existing.Brand
                : BrandText.Trim();

            if (!IsValidText(brand))
            {
                StatusMessage = "Бренд должен содержать только буквы, цифры, пробелы, точку или дефис.";
                return;
            }

            decimal volume;
            if (string.IsNullOrWhiteSpace(VolumeText))
            {
                volume = existing.Volume;
            }
            else if (!TryParsePositiveDecimal(VolumeText, out volume))
            {
                StatusMessage = "Объём должен быть положительным числом (например, 0,5 или 1,5).";
                return;
            }

            decimal price;
            if (string.IsNullOrWhiteSpace(PriceText))
            {
                price = existing.Price;
            }
            else if (!TryParsePositiveDecimal(PriceText, out price))
            {
                StatusMessage = "Цена должна быть положительным числом.";
                return;
            }

            if (!model.UpdateWaterBottle(id, name, brand, volume, price))
            {
                StatusMessage = "Бутылка с таким ID не найдена.";
                return;
            }

            StatusMessage = "Данные бутылки обновлены.";
            Reload();
            SelectedBottle = WaterBottles.FirstOrDefault(bottle => bottle.ID == id);
        }

        private void DeleteWaterBottle()
        {
            if (!TryParseId(IdText, out int id))
            {
                StatusMessage = "ID должен быть целым положительным числом.";
                return;
            }

            if (!model.DeleteWaterBottle(id))
            {
                StatusMessage = "Бутылка с таким ID не найдена.";
                return;
            }

            StatusMessage = "Бутылка воды удалена.";
            Reload();
            ClearInput();
        }

        private void Refresh()
        {
            Reload();
            StatusMessage = "Загружено бутылок: " + WaterBottles.Count + ".";
        }

        private void ShowBrandCounts()
        {
            List<BrandCountDto> items = model.GroupByBrand()
                .Select(pair => new BrandCountDto(pair.Key, pair.Value.Count))
                .OrderBy(item => item.Brand)
                .ToList();

            OpenChild(new BrandCountViewModel(items));
        }

        private void ShowAveragePrices()
        {
            List<BrandAveragePriceDto> items = model.AveragePriceByBrand()
                .Select(pair => new BrandAveragePriceDto(pair.Key, pair.Value))
                .OrderBy(item => item.Brand)
                .ToList();

            OpenChild(new AveragePriceViewModel(items));
        }

        /// <summary>
        /// Синхронизировать DTO-коллекцию с данными бизнес-логики.
        /// Вызывается после каждого обращения к модели.
        /// </summary>
        private void Reload()
        {
            int? selectedId = SelectedBottle == null ? (int?)null : SelectedBottle.ID;

            WaterBottles.RaiseListChangedEvents = false;
            WaterBottles.Clear();

            foreach (WaterBottle bottle in model.GetAll().OrderBy(bottle => bottle.ID))
            {
                WaterBottles.Add(ToDto(bottle));
            }

            WaterBottles.RaiseListChangedEvents = true;
            WaterBottles.ResetBindings();

            SelectedBottle = selectedId.HasValue
                ? WaterBottles.FirstOrDefault(bottle => bottle.ID == selectedId.Value)
                : null;
        }

        private static WaterBottleDto ToDto(WaterBottle bottle)
        {
            return new WaterBottleDto
            {
                ID = bottle.ID,
                Name = bottle.Name,
                Brand = bottle.Brand,
                Volume = bottle.Volume,
                Price = bottle.Price
            };
        }

        private void FillInputFromSelected()
        {
            if (SelectedBottle == null)
            {
                ClearInput();
                return;
            }

            IdText = SelectedBottle.ID.ToString();
            NameText = SelectedBottle.Name;
            BrandText = SelectedBottle.Brand;
            VolumeText = SelectedBottle.Volume.ToString();
            PriceText = SelectedBottle.Price.ToString();
        }

        private void ClearInput()
        {
            IdText = string.Empty;
            NameText = string.Empty;
            BrandText = string.Empty;
            VolumeText = string.Empty;
            PriceText = string.Empty;
        }

        private bool TryReadInput(
            out int id,
            out string name,
            out string brand,
            out decimal volume,
            out decimal price)
        {
            id = 0;
            name = string.Empty;
            brand = string.Empty;
            volume = 0m;
            price = 0m;

            if (!TryParseId(IdText, out id))
            {
                StatusMessage = "ID должен быть целым положительным числом.";
                return false;
            }

            name = NameText.Trim();
            if (!IsValidText(name))
            {
                StatusMessage = "Название должно содержать только буквы, цифры, пробелы, точку или дефис.";
                return false;
            }

            brand = BrandText.Trim();
            if (!IsValidText(brand))
            {
                StatusMessage = "Бренд должен содержать только буквы, цифры, пробелы, точку или дефис.";
                return false;
            }

            if (!TryParsePositiveDecimal(VolumeText, out volume))
            {
                StatusMessage = "Объём должен быть положительным числом (например, 0,5 или 1,5).";
                return false;
            }

            if (!TryParsePositiveDecimal(PriceText, out price))
            {
                StatusMessage = "Цена должна быть положительным числом.";
                return false;
            }

            return true;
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
