namespace WinFormsApp1
{
    partial class UserControl1
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            dataGridView1 = new DataGridView();
            productSkDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            productNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            brandIdDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            categoryFkDataGridViewTextBoxColumn = new DataGridViewComboBoxColumn();
            categoryBindingSource = new BindingSource(components);
            listPriceDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            productBindingSource = new BindingSource(components);
            button1 = new Button();
            button2 = new Button();
            listBox1 = new ListBox();
            comboBox1 = new ComboBox();
            brandBindingSource = new BindingSource(components);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)categoryBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)productBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)brandBindingSource).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { productSkDataGridViewTextBoxColumn, productNameDataGridViewTextBoxColumn, brandIdDataGridViewTextBoxColumn, categoryFkDataGridViewTextBoxColumn, listPriceDataGridViewTextBoxColumn });
            dataGridView1.DataSource = productBindingSource;
            dataGridView1.Location = new Point(77, 238);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(840, 188);
            dataGridView1.TabIndex = 0;
            // 
            // productSkDataGridViewTextBoxColumn
            // 
            productSkDataGridViewTextBoxColumn.DataPropertyName = "ProductSk";
            productSkDataGridViewTextBoxColumn.HeaderText = "ProductSk";
            productSkDataGridViewTextBoxColumn.MinimumWidth = 6;
            productSkDataGridViewTextBoxColumn.Name = "productSkDataGridViewTextBoxColumn";
            productSkDataGridViewTextBoxColumn.Width = 125;
            // 
            // productNameDataGridViewTextBoxColumn
            // 
            productNameDataGridViewTextBoxColumn.DataPropertyName = "ProductName";
            productNameDataGridViewTextBoxColumn.HeaderText = "ProductName";
            productNameDataGridViewTextBoxColumn.MinimumWidth = 6;
            productNameDataGridViewTextBoxColumn.Name = "productNameDataGridViewTextBoxColumn";
            productNameDataGridViewTextBoxColumn.Width = 125;
            // 
            // brandIdDataGridViewTextBoxColumn
            // 
            brandIdDataGridViewTextBoxColumn.DataPropertyName = "BrandId";
            brandIdDataGridViewTextBoxColumn.HeaderText = "BrandId";
            brandIdDataGridViewTextBoxColumn.MinimumWidth = 6;
            brandIdDataGridViewTextBoxColumn.Name = "brandIdDataGridViewTextBoxColumn";
            brandIdDataGridViewTextBoxColumn.Width = 125;
            // 
            // categoryFkDataGridViewTextBoxColumn
            // 
            categoryFkDataGridViewTextBoxColumn.DataPropertyName = "CategoryFk";
            categoryFkDataGridViewTextBoxColumn.DataSource = categoryBindingSource;
            categoryFkDataGridViewTextBoxColumn.DisplayMember = "CategoryName";
            categoryFkDataGridViewTextBoxColumn.HeaderText = "CategoryFk";
            categoryFkDataGridViewTextBoxColumn.MinimumWidth = 6;
            categoryFkDataGridViewTextBoxColumn.Name = "categoryFkDataGridViewTextBoxColumn";
            categoryFkDataGridViewTextBoxColumn.Resizable = DataGridViewTriState.True;
            categoryFkDataGridViewTextBoxColumn.SortMode = DataGridViewColumnSortMode.Automatic;
            categoryFkDataGridViewTextBoxColumn.ValueMember = "CategorySk";
            categoryFkDataGridViewTextBoxColumn.Width = 125;
            // 
            // categoryBindingSource
            // 
            categoryBindingSource.DataSource = typeof(Models.Category);
            // 
            // listPriceDataGridViewTextBoxColumn
            // 
            listPriceDataGridViewTextBoxColumn.DataPropertyName = "ListPrice";
            listPriceDataGridViewTextBoxColumn.HeaderText = "ListPrice";
            listPriceDataGridViewTextBoxColumn.MinimumWidth = 6;
            listPriceDataGridViewTextBoxColumn.Name = "listPriceDataGridViewTextBoxColumn";
            listPriceDataGridViewTextBoxColumn.Width = 125;
            // 
            // productBindingSource
            // 
            productBindingSource.DataSource = typeof(Models.Product);
            // 
            // button1
            // 
            button1.Location = new Point(77, 180);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 1;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(77, 447);
            button2.Name = "button2";
            button2.Size = new Size(94, 29);
            button2.TabIndex = 2;
            button2.Text = "button2";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(918, 18);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(150, 104);
            listBox1.TabIndex = 3;
            // 
            // comboBox1
            // 
            comboBox1.DataSource = brandBindingSource;
            comboBox1.DisplayMember = "BrandName";
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(361, 181);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(151, 28);
            comboBox1.TabIndex = 4;
            comboBox1.ValueMember = "BrandSk";
            // 
            // brandBindingSource
            // 
            brandBindingSource.DataSource = typeof(Models.Brand);
            // 
            // UserControl1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(comboBox1);
            Controls.Add(listBox1);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(dataGridView1);
            Name = "UserControl1";
            Size = new Size(1016, 557);
            Load += UserControl1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)categoryBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)productBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)brandBindingSource).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private BindingSource productBindingSource;
        private Button button1;
        private Button button2;
        private ListBox listBox1;
        private ComboBox comboBox1;
        private DataGridViewTextBoxColumn productSkDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn productNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn brandIdDataGridViewTextBoxColumn;
        private DataGridViewComboBoxColumn categoryFkDataGridViewTextBoxColumn;
        private BindingSource categoryBindingSource;
        private DataGridViewTextBoxColumn listPriceDataGridViewTextBoxColumn;
        private BindingSource brandBindingSource;
    }
}
