namespace ConsoleApp1
{
    /// <summary>
    /// Точка запуска консольного представления, расположенная на уровне View.
    /// Presenter создаёт представление через этот класс.
    /// </summary>
    public static class ConsoleViewStarter
    {
        /// <summary>
        /// Создаёт экземпляр консольного представления.
        /// </summary>
        public static ConsoleView CreateView()
        {
            return new ConsoleView();
        }

        /// <summary>
        /// Запускает цикл консольного меню.
        /// </summary>
        public static void Start(ConsoleView view)
        {
            view.Run();
        }
    }
}
