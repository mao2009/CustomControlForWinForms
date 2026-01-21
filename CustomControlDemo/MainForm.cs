using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using CustomControlForWinForms;

namespace CustomControlDemo
{
    public partial class MainForm : Form
    {
        private BindingList<Product> _products = new BindingList<Product>();

        public MainForm()
        {
            InitializeComponent();
            SetupSampleData();
        }

        private void SetupSampleData()
        {
            // サンプルデータ
            for (int i = 1; i <= 105; i++)
            {
                _products.Add(new Product 
                {
                    Id = i, 
                    Name = $"商品サンプル {i:D3}", 
                    Price = 100 * i,
                    Category = new Category { Name = i % 2 == 0 ? "家電" : "雑貨" }
                });
            }

            // DataGridViewの設定
            customDataGridView1.AutoGenerateColumns = false;
            customDataGridView1.DataSource = _products;

            // ページングの設定
            pagingControl.TotalCount = _products.Count;
            pagingControl.PageSize = 20;
            pagingControl.EventPaging += PagingControl_EventPaging;
        }

        private void PagingControl_EventPaging(EventArgs e)
        {
            // 実際はここでDBからデータを取得するが、デモなのでメッセージ表示
            MessageBox.Show($"ページ {pagingControl.CurrentPage} を読み込みます。");
        }

        private void btnCheckValue_Click(object sender, EventArgs e)
        {
            string msg = $"数値入力: {numberTextBox1.Text}\n" +
                         $"プレースホルダー付き: {customTextBox1.Text}";
            MessageBox.Show(msg, "入力確認");
        }
    }

    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public Category Category { get; set; }
    }

    public class Category
    {
        public string Name { get; set; }
    }
}
