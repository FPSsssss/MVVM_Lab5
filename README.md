# Лабораторная работа №5 — MVVM (ViewModel First)

Готовый проект переработан под паттерн **MVVM** с подходом **ViewModel First**.
Предметная область осталась прежней — **«Бутылка воды»**.

## Что сделано по заданию

1. **Добавлен новый проект View — WPF** (`WpfView`).
   В code-behind окон нет логики: `DataContext` назначает `ViewManager`,
   поэтому окна содержат только `InitializeComponent()`.

2. **В слое View созданы `ViewManager` и базовый класс `View`**
   (`WpfView/View.cs`, `WpfView/ViewManager.cs`).
   `ViewManager` хранит соответствие `ViewModel -> View`
   и создаёт окна по явно зарегистрированным фабрикам.

3. **В слое Presenter созданы базовый `ViewModel`, его наследники и `ViewModelManager`**
   (`ViewModels/ViewModel.cs`, `ViewModels/WaterBottleViewModel.cs`,
   `ViewModels/ViewModelManager.cs`).
   `ViewModelManager` показывает ViewModel через интерфейс `IViewManager`
   и обрабатывает запросы на открытие дочерних окон.

4. **Слои DAL, Model и BusinessLogical не изменялись.**
   `DataAccessLayer`, `ClassLibrary1`, `BusinessLogical` остались в исходном виде.

5. **`INotifyPropertyChanged` перенесён на DTO.**
   DTO находятся в `Shared`:
   `WaterBottleDto`, `BrandCountDto`, `BrandAveragePriceDto`
   (общая база — `ObservableObject`).
   ViewModel работает именно с DTO, а таблица использует
   `BindingList<WaterBottleDto>`.

6. **Данные синхронизируются после работы с моделью.**
   После `AddWaterBottle`, `UpdateWaterBottle`, `DeleteWaterBottle`
   ViewModel заново читает данные через `IModel.GetAll()`
   и перестраивает `BindingList<WaterBottleDto>`.

7. **ViewModel First.**
   Сначала создаётся ViewModel, затем `ViewManager` создаёт для неё окно
   и назначает `DataContext`. ViewModel не знает о конкретном окне.

8. **Без рефлексии и без приведения к `object`.**
   Окна и ViewModel связываются через явные фабрики
   `ViewManager.Register<TViewModel, TView>(...)`,
   а данные передаются в типизированных DTO, а не в `object[]`.

## Структура решения

```
LAB5_MVVM.sln                    — решение (открывать в Visual Studio 2022)
├── ClassLibrary1                — доменная модель (WaterBottle) — без изменений
├── BusinessLogical              — бизнес-логика (IModel, Logic, ReportService) — без изменений
├── DataAccessLayer              — доступ к данным (EF + Dapper) — без изменений
├── Shared                       — DTO с INotifyPropertyChanged + старые MVP-контракты
├── ViewModels                   — MVVM: ViewModel, ViewModelManager, команды
├── WpfView                      — новое WPF-представление: View, ViewManager, окна
├── Presenter                    — точка входа и композиция приложения
├── ConsoleApp1                  — старое консольное представление (ЛР4, не используется)
└── WindowsFormsApp1             — старое WinForms-представление (ЛР4, не используется)
```

Папки `bin`, `obj`, `.vs` создаются автоматически при сборке.

## Как работает ViewModel First

```
Program.Main
  → создаёт IModel через Ninject
  → создаёт ViewManager и регистрирует фабрики окон
  → создаёт ViewModelManager
  → создаёт WaterBottleViewModel (ViewModel First)
  → ViewModelManager.Show(vm)
      → ViewManager создаёт MainWindow для WaterBottleViewModel
      → View.AttachViewModel(vm) назначает DataContext
      → vm.ChildViewModelRequested → открытие окон отчётов
```

## Команды и отчёты

В главном окне доступны команды:

- `AddCommand` — добавить бутылку;
- `UpdateCommand` — изменить выбранную бутылку;
- `DeleteCommand` — удалить бутылку;
- `RefreshCommand` — перечитать данные из модели;
- `ShowBrandCountsCommand` — открыть окно «Количество бутылок по брендам»;
- `ShowAveragePricesCommand` — открыть окно «Средняя цена по брендам».

Каждое окно отчёта — отдельный `ViewModel`
(`BrandCountViewModel`, `AveragePriceViewModel`) и отдельный `View`.
Это демонстрирует многооконный ViewModel First.

## Как открыть и запустить

1. Открыть `LAB5_MVVM.sln` в Visual Studio 2022.
2. Проект запуска по умолчанию — `Presenter`.
3. Сборка: **Сборка → Пересобрать решение**.
4. Запуск: `F5` (или `Ctrl+F5`).

При первом открытии Visual Studio автоматически восстановит NuGet-пакеты
(Ninject, EntityFramework, Dapper). Папка `packages` в репозиторий не включена,
так как её содержимое восстанавливается из `packages.config`.

Строка подключения находится в `Presenter/App.config`
(`Data Source=(LocalDB)\MSSQLLocalDB`). Таблица `dbo.WaterBottles`
создаётся автоматически при первом запуске.

## Что было в ЛР4 и что изменилось

В ЛР4 использовался MVP: `IView` + `WaterBottlePresenter`, а данные
передавались в виде `IEnumerable<IEnumerable<object>>`.
В ЛР5 добавлен слой `ViewModels`, WPF-проект `WpfView`,
DTO с `INotifyPropertyChanged`, `BindingList` и команды `ICommand`.
Старые MVP-проекты оставлены в решении как история предыдущей работы,
но точка входа `Presenter` теперь запускает WPF-приложение на MVVM.
