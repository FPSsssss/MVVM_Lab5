namespace WpfView
{
    /// <summary>
    /// Главное окно приложения. В code-behind нет логики:
    /// DataContext назначает ViewManager (ViewModel First).
    /// </summary>
    public partial class MainWindow : View
    {
        public MainWindow()
        {
            InitializeComponent();
        }
    }
}
