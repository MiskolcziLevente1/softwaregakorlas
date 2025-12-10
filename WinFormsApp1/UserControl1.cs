using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class UserControl1 : UserControl
    {
        Models.SeBikestoreContext context = new Models.SeBikestoreContext();
        public UserControl1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var current = productBindingSource.Current as Models.Product;
            if (current != null)
            {
                context.Products.Remove(current);
                context.SaveChanges();
                productBindingSource.DataSource = context.Products.ToList();
            }
        }

        private void UserControl1_Load(object sender, EventArgs e)
        {
            productBindingSource.DataSource = context.Products.ToList();
            brandBindingSource.DataSource = context.Brands.ToList();
            categoryBindingSource.DataSource = context.Categories.ToList();
            dataGridView1.DataSource = productBindingSource;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV fájl|*.xlsx";
            sfd.FileName = "export.xlsx";
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                var book = new XLWorkbook();
                var sheet = book.Worksheets.Add("Products");
                var data = context.Products.ToList();
                for (int i = 0; i < data.Count; i++)
                {
                    sheet.Cell(i + 1, 1).Value = data[i].ProductSk;
                    sheet.Cell(i+1, 1).Style.Fill.BackgroundColor = XLColor.AliceBlue;
                    sheet.Cell(i + 1, 1).Value = data[i].ProductName;
                    sheet.Cell(i + 1, 1).Value = data[i].BrandId;
                    sheet.Cell(i + 1, 1).Value = data[i].CategoryFk;
                    sheet.Cell(i + 1, 1).Value = data[i].ModelYear;
                    sheet.Cell(i + 1, 1).Value = data[i].ListPrice;

                }
                book.SaveAs(sfd.FileName);
            }
        }
    }
}
