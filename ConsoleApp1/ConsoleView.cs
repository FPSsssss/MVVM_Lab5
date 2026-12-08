using Shared;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ConsoleApp1
{
    /// <summary>
    /// Консольное представление в архитектуре MVP.
    /// Оно пассивно: сообщает события Presenter'у,
    /// а данные отображает через методы интерфейса <see cref="IView"/>.
    /// </summary>
    public class ConsoleView : IView
    {
        private List<object[]> lastRows = new List<object[]>();

        /// <summary>Запрошено добавление бутылки воды.</summary>
        public event EventHandler<WaterBottleInputEventArgs> AddWaterBottleRequested;

        /// <summary>Запрошено изменение бутылки воды.</summary>
        public event EventHandler<WaterBottleInputEventArgs> UpdateWaterBottleRequested;

        /// <summary>Запрошено удаление бутылки воды.</summary>
        public event EventHandler<WaterBottleIdEventArgs> DeleteWaterBottleRequested;

        /// <summary>Запрошен вывод списка бутылок воды.</summary>
        public event EventHandler ShowWaterBottlesRequested;

        /// <summary>Запрошен отчёт о количестве бутылок по брендам.</summary>
        public event EventHandler ShowBrandCountsRequested;

        /// <summary>Запрошен отчёт о средней цене по брендам.</summary>
        public event EventHandler ShowAveragePricesRequested;

        /// <summary>
        /// Запустить цикл консольного меню.
        /// </summary>
        public void Run()
        {
            bool exit = false;

            while (!exit)
            {
                PrintMenu();
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        RequestAddWaterBottle();
                        break;
                    case "2":
                        RequestDeleteWaterBottle();
                        break;
                    case "3":
                        ShowWaterBottlesRequested?.Invoke(this, EventArgs.Empty);
                        break;
                    case "4":
                        RequestUpdateWaterBottle();
                        break;
                    case "5":
                        ShowBrandCountsRequested?.Invoke(this, EventArgs.Empty);
                        break;
                    case "6":
                        ShowAveragePricesRequested?.Invoke(this, EventArgs.Empty);
                        break;
                    case "0":
                        exit = true;
                        break;
                    default:
                        ShowError("Неверный пункт меню.");
                        break;
                }

                if (!exit)
                {
                    Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
        }

        /// <summary>
        /// Перерисовать представление данными, переданными моделью.
        /// </summary>
        public void RedrawForm(IEnumerable<IEnumerable<object>> data)
        {
            lastRows = data.Select(row => row.ToArray()).ToList();

            if (lastRows.Count == 0)
            {
                Console.WriteLine("Список пуст.");
                return;
            }

            Console.WriteLine(
                $"{"ID",-5} {"Название",-25} {"Бренд",-18} {"Объём, л",10} {"Цена, руб.",12}");
            foreach (object[] row in lastRows)
            {
                Console.WriteLine(
                    $"{row[0],-5} {row[1],-25} {row[2],-18} {Convert.ToDecimal(row[3]),10:F2} {Convert.ToDecimal(row[4]),12:F2}");
            }
        }

        /// <summary>
        /// Отобразить отчёт о количестве бутылок по брендам.
        /// </summary>
        public void ShowBrandCounts(IReadOnlyList<BrandCountDto> items)
        {
            if (items.Count == 0)
            {
                Console.WriteLine("Данных нет.");
                return;
            }

            Console.WriteLine($"{"Бренд",-20} {"Количество",10}");
            foreach (BrandCountDto item in items)
            {
                Console.WriteLine($"{item.Brand,-20} {item.Count,10}");
            }
        }

        /// <summary>
        /// Отобразить отчёт о средней цене по брендам.
        /// </summary>
        public void ShowAveragePrices(IReadOnlyList<BrandAveragePriceDto> items)
        {
            if (items.Count == 0)
            {
                Console.WriteLine("Данных нет.");
                return;
            }

            Console.WriteLine($"{"Бренд",-20} {"Средняя цена, руб.",18}");
            foreach (BrandAveragePriceDto item in items)
            {
                Console.WriteLine($"{item.Brand,-20} {item.AveragePrice,18:F2}");
            }
        }

        /// <summary>
        /// Вывести сообщение об ошибке.
        /// </summary>
        public void ShowError(string message)
        {
            ConsoleColor previousColor = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(message);
            Console.ForegroundColor = previousColor;
        }

        /// <summary>
        /// Вывести информационное сообщение.
        /// </summary>
        public void ShowInfo(string message)
        {
            Console.WriteLine(message);
        }

        /// <summary>
        /// В консольном представлении отдельного хранилища ввода нет,
        /// поэтому очищать нечего.
        /// </summary>
        public void ClearWaterBottleInput()
        {
        }

        private static void PrintMenu()
        {
            Console.WriteLine("Бутылки воды");
            Console.WriteLine("1. Добавить бутылку");
            Console.WriteLine("2. Удалить бутылку");
            Console.WriteLine("3. Показать все бутылки");
            Console.WriteLine("4. Изменить бутылку");
            Console.WriteLine("5. Количество бутылок по брендам");
            Console.WriteLine("6. Средняя цена по брендам");
            Console.WriteLine("0. Выход");
            Console.Write("Выбор: ");
        }

        private void RequestAddWaterBottle()
        {
            Console.Write("Введите ID: ");
            string id = Console.ReadLine();

            Console.Write("Введите название: ");
            string name = Console.ReadLine();

            Console.Write("Введите бренд: ");
            string brand = Console.ReadLine();

            Console.Write("Введите объём (л): ");
            string volume = Console.ReadLine();

            Console.Write("Введите цену (руб.): ");
            string price = Console.ReadLine();

            AddWaterBottleRequested?.Invoke(
                this,
                new WaterBottleInputEventArgs(id, name, brand, volume, price));
        }

        private void RequestDeleteWaterBottle()
        {
            ShowWaterBottlesRequested?.Invoke(this, EventArgs.Empty);

            Console.Write("Введите ID для удаления: ");
            string id = Console.ReadLine();

            DeleteWaterBottleRequested?.Invoke(this, new WaterBottleIdEventArgs(id));
        }

        private void RequestUpdateWaterBottle()
        {
            ShowWaterBottlesRequested?.Invoke(this, EventArgs.Empty);

            Console.Write("Введите ID бутылки для изменения: ");
            string idText = Console.ReadLine();

            object[] existing = FindRow(idText);

            Console.Write($"Название [{existing?[1] ?? ""}]: ");
            string name = Console.ReadLine();

            Console.Write($"Бренд [{existing?[2] ?? ""}]: ");
            string brand = Console.ReadLine();

            Console.Write($"Объём [{FormatNumber(existing, 3)}]: ");
            string volume = Console.ReadLine();

            Console.Write($"Цена [{FormatNumber(existing, 4)}]: ");
            string price = Console.ReadLine();

            UpdateWaterBottleRequested?.Invoke(
                this,
                new WaterBottleInputEventArgs(idText, name, brand, volume, price));
        }

        private object[] FindRow(string idText)
        {
            int id;
            if (!int.TryParse(idText, out id))
                return null;

            return lastRows.FirstOrDefault(row => Convert.ToInt32(row[0]) == id);
        }

        private static string FormatNumber(object[] row, int index)
        {
            return row == null
                ? string.Empty
                : Convert.ToDecimal(row[index]).ToString("F2");
        }
    }
}
