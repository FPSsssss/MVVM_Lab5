using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    /// <summary>
    /// Главная форма приложения. В архитектуре MVP является пассивным
    /// представлением: не содержит бизнес-логики, сообщает события
    /// Presenter'у и отображает переданные ему данные.
    /// </summary>
    public partial class Form1 : Form, IView
    {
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

        public Form1()
        {
            InitializeComponent();

            dataGridView1.CurrentCellChanged += dataGridView1_CurrentCellChanged;
        }

        /// <summary>
        /// При первом показе формы запросить у Presenter'а список бутылок.
        /// </summary>
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            ShowWaterBottlesRequested?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// Перерисовать форму данными, переданными моделью.
        /// </summary>
        public void RedrawForm(IEnumerable<IEnumerable<object>> data)
        {
            dataGridView1.Rows.Clear();

            foreach (IEnumerable<object> row in data)
            {
                dataGridView1.Rows.Add(row.ToArray());
            }
        }

        /// <summary>
        /// Показать отчёт о количестве бутылок по брендам.
        /// </summary>
        public void ShowBrandCounts(IReadOnlyList<BrandCountDto> items)
        {
            using (var form = new Form3(items))
            {
                form.ShowDialog(this);
            }
        }

        /// <summary>
        /// Показать отчёт о средней цене по брендам.
        /// </summary>
        public void ShowAveragePrices(IReadOnlyList<BrandAveragePriceDto> items)
        {
            using (var form = new Form2(items))
            {
                form.ShowDialog(this);
            }
        }

        /// <summary>
        /// Вывести сообщение об ошибке.
        /// </summary>
        public void ShowError(string message)
        {
            MessageBox.Show(this, message, "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        /// <summary>
        /// Вывести информационное сообщение.
        /// </summary>
        public void ShowInfo(string message)
        {
            MessageBox.Show(this, message, "Сообщение",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Очистить поля ввода.
        /// </summary>
        public void ClearWaterBottleInput()
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AddWaterBottleRequested?.Invoke(this, ReadInput());
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DeleteWaterBottleRequested?.Invoke(
                this,
                new WaterBottleIdEventArgs(textBox1.Text));
        }

        private void button5_Click(object sender, EventArgs e)
        {
            UpdateWaterBottleRequested?.Invoke(this, ReadInput());
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ShowBrandCountsRequested?.Invoke(this, EventArgs.Empty);
        }

        private void Button4_Click(object sender, EventArgs e)
        {
            ShowAveragePricesRequested?.Invoke(this, EventArgs.Empty);
        }

        private void dataGridView1_CurrentCellChanged(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;

            DataGridViewRow row = dataGridView1.CurrentRow;
            textBox1.Text = row.Cells["colID"].Value?.ToString() ?? "";
            textBox2.Text = row.Cells["colName"].Value?.ToString() ?? "";
            textBox3.Text = row.Cells["colBrand"].Value?.ToString() ?? "";
            textBox4.Text = row.Cells["colVolume"].Value?.ToString() ?? "";
            textBox5.Text = row.Cells["colPrice"].Value?.ToString() ?? "";
        }

        /// <summary>
        /// Прочитать введённые пользователем значения в аргументы события.
        /// </summary>
        private WaterBottleInputEventArgs ReadInput()
        {
            return new WaterBottleInputEventArgs(
                textBox1.Text,
                textBox2.Text,
                textBox3.Text,
                textBox4.Text,
                textBox5.Text);
        }
    }
}
