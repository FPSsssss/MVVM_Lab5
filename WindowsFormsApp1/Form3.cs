using Shared;
using System.Collections.Generic;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    /// <summary>
    /// Форма отчёта о количестве бутылок по брендам.
    /// Получает готовые DTO от Presenter'а и только отображает их.
    /// </summary>
    public partial class Form3 : Form
    {
        public Form3(IReadOnlyList<BrandCountDto> items)
        {
            InitializeComponent();

            foreach (BrandCountDto item in items)
            {
                dataGridView1.Rows.Add(item.Brand, item.Count);
            }
        }
    }
}
