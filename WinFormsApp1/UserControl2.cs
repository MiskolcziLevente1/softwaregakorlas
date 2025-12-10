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
    public partial class UserControl2 : UserControl
    {
        Models.SeBikestoreContext context = new Models.SeBikestoreContext();
        public UserControl2()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            var selected = (from x in context.Brands
                            where x.BrandName.Contains(textBox1.Text)
                            select x).ToList();
            listBox1.DataSource = selected;
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            var selected = (from x in context.Products
                            where x.ProductName.Contains(textBox2.Text)
                            select x).ToList();
            listBox2.DataSource = selected;
        }

        private void UserControl2_Load(object sender, EventArgs e)
        {
            productBindingSource.DataSource = context.Products.ToList();
            brandBindingSource.DataSource = context.Brands.ToList();
            listBox1.DataSource = context.Brands.ToList();
            listBox2.DataSource = context.Products.ToList();
        }
    }
}
