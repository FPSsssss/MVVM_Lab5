# Лабораторная работа №5 — MVVM (ViewModel First)

Проект переработан под паттерн **MVVM** с подходом **ViewModel First**.
Предметная область — **«Бутылка воды»**.

## Архитектура

- `ClassLibrary1` — доменная модель (`WaterBottle`).
- `BusinessLogical` — бизнес-логика (`IModel`, `Logic`, `ReportService`).
- `DataAccessLayer` — доступ к данным (EF + Dapper).
- `Shared` — DTO с `INotifyPropertyChanged` и общие контракты.
- `ViewModels` — `ViewModel`, `WaterBottleViewModel`, `BrandCountViewModel`,
  `AveragePriceViewModel`, `RelayCommand`.
- `WpfView` — WPF-представление: базовый `View`, `ViewManager` и окна.
- `Presenter` — точка входа и композиция приложения.
- `ConsoleApp1`, `WindowsFormsApp1` — старые представления ЛР4 (не используются).

### Запуск окон через ViewManager

`ViewManager` — единый менеджер окон слоя View:

1. В `Program.Main` через `ViewManager.Register<TViewModel, TView>` регистрируются
   фабрики окон для `WaterBottleViewModel`, `BrandCountViewModel`,
   `AveragePriceViewModel`.
2. `ViewManager.Show(viewModel)` сам создаёт окно по фабрике, назначает
   `DataContext` и показывает окно.
3. `ViewManager` подписывается на `ViewModel.ChildViewModelRequested`,
   поэтому дочерние окна отчётов открываются тоже через менеджер.
4. Для дочерних окон устанавливается `Owner` — главное окно.
5. При закрытии окна подписка снимается, чтобы не было утечек.

В `Presenter.Program` нет промежуточного `ViewModelManager`: главное окно
запускается напрямую через `viewManager.Show(mainViewModel)`.

### ViewModel First

```
Program.Main
  → создаёт IModel через Ninject
  → создаёт ViewManager и регистрирует фабрики окон
  → создаёт WaterBottleViewModel
  → viewManager.Show(mainViewModel)
      → ViewManager создаёт MainWindow
      → View.AttachViewModel(vm) назначает DataContext
      → vm.ChildViewModelRequested → ViewManager.Show(childViewModel)
```

## Команды и отчёты

- `AddCommand` — добавить бутылку;
- `UpdateCommand` — изменить выбранную бутылку;
- `DeleteCommand` — удалить бутылку;
- `RefreshCommand` — перечитать данные из модели;
- `ShowBrandCountsCommand` — окно «Количество бутылок по брендам»;
- `ShowAveragePricesCommand` — окно «Средняя цена по брендам».

## Как открыть и запустить

1. Открыть `LAB5_MVVM.sln` в Visual Studio 2022.
2. Проект запуска по умолчанию — `Presenter`.
3. Сборка: **Сборка → Пересобрать решение**.
4. Запуск: `F5` (или `Ctrl+F5`).

Строка подключения находится в `Presenter/App.config`
(`Data Source=(LocalDB)\MSSQLLocalDB`). Таблица `dbo.WaterBottles`
создаётся автоматически при первом запуске.
