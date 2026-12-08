using Shared;
using System.Collections.Generic;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    /// <summary>
    /// Форма отчёта о средней цене бутылок по брендам.
    /// Получает готовые DTO от Presenter'а и только отображает их.
    /// </summary>
    public partial class Form2 : Form
    {
        public Form2(IReadOnlyList<BrandAveragePriceDto> items)
        {
            InitializeComponent();

            foreach (BrandAveragePriceDto item in items)
            {
                dataGridView1.Rows.Add(item.Brand, item.AveragePrice);
            }

            dataGridView1.Columns["Column2"].DefaultCellStyle.Format = "N2";
        }
    }
}
