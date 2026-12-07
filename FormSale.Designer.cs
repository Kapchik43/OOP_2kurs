namespace ComputerStoreApp
{
    partial class FormSale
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            dateTimePickerSaleDate = new DateTimePicker();
            label2 = new Label();
            comboBoxProduct = new ComboBox();
            label3 = new Label();
            numericUpDownCount = new NumericUpDown();
            label4 = new Label();
            numericUpDownSalePrice = new NumericUpDown();
            buttonAddProduct = new Button();
            dataGridViewSaleProducts = new DataGridView();
            buttonCancel = new Button();
            buttonSave = new Button();
            ((System.ComponentModel.ISupportInitialize)numericUpDownCount).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownSalePrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewSaleProducts).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(84, 15);
            label1.TabIndex = 0;
            label1.Text = "Дата продажи";
            // 
            // dateTimePickerSaleDate
            // 
            dateTimePickerSaleDate.Location = new Point(107, 9);
            dateTimePickerSaleDate.Name = "dateTimePickerSaleDate";
            dateTimePickerSaleDate.Size = new Size(200, 23);
            dateTimePickerSaleDate.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 46);
            label2.Name = "label2";
            label2.Size = new Size(40, 15);
            label2.TabIndex = 2;
            label2.Text = "Товар";
            // 
            // comboBoxProduct
            // 
            comboBoxProduct.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxProduct.FormattingEnabled = true;
            comboBoxProduct.Location = new Point(107, 43);
            comboBoxProduct.Name = "comboBoxProduct";
            comboBoxProduct.Size = new Size(200, 23);
            comboBoxProduct.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 83);
            label3.Name = "label3";
            label3.Size = new Size(46, 15);
            label3.TabIndex = 4;
            label3.Text = "Кол-во";
            // 
            // numericUpDownCount
            // 
            numericUpDownCount.Location = new Point(107, 81);
            numericUpDownCount.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numericUpDownCount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownCount.Name = "numericUpDownCount";
            numericUpDownCount.Size = new Size(200, 23);
            numericUpDownCount.TabIndex = 5;
            numericUpDownCount.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(14, 124);
            label4.Name = "label4";
            label4.Size = new Size(87, 15);
            label4.TabIndex = 6;
            label4.Text = "Цена продажи";
            // 
            // numericUpDownSalePrice
            // 
            numericUpDownSalePrice.DecimalPlaces = 2;
            numericUpDownSalePrice.Location = new Point(107, 122);
            numericUpDownSalePrice.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            numericUpDownSalePrice.Name = "numericUpDownSalePrice";
            numericUpDownSalePrice.Size = new Size(200, 23);
            numericUpDownSalePrice.TabIndex = 7;
            // 
            // buttonAddProduct
            // 
            buttonAddProduct.Location = new Point(12, 163);
            buttonAddProduct.Name = "buttonAddProduct";
            buttonAddProduct.Size = new Size(101, 23);
            buttonAddProduct.TabIndex = 8;
            buttonAddProduct.Text = "Добавить товар";
            buttonAddProduct.UseVisualStyleBackColor = true;
            // 
            // dataGridViewSaleProducts
            // 
            dataGridViewSaleProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewSaleProducts.Location = new Point(14, 200);
            dataGridViewSaleProducts.Name = "dataGridViewSaleProducts";
            dataGridViewSaleProducts.Size = new Size(774, 209);
            dataGridViewSaleProducts.TabIndex = 9;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(624, 415);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(75, 23);
            buttonCancel.TabIndex = 11;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(705, 415);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(75, 23);
            buttonSave.TabIndex = 10;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            // 
            // FormSale
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonCancel);
            Controls.Add(buttonSave);
            Controls.Add(dataGridViewSaleProducts);
            Controls.Add(buttonAddProduct);
            Controls.Add(numericUpDownSalePrice);
            Controls.Add(label4);
            Controls.Add(numericUpDownCount);
            Controls.Add(label3);
            Controls.Add(comboBoxProduct);
            Controls.Add(label2);
            Controls.Add(dateTimePickerSaleDate);
            Controls.Add(label1);
            Name = "FormSale";
            Text = "Новая продажа";
            ((System.ComponentModel.ISupportInitialize)numericUpDownCount).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownSalePrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewSaleProducts).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DateTimePicker dateTimePickerSaleDate;
        private Label label2;
        private ComboBox comboBoxProduct;
        private Label label3;
        private NumericUpDown numericUpDownCount;
        private Label label4;
        private NumericUpDown numericUpDownSalePrice;
        private Button buttonAddProduct;
        private DataGridView dataGridViewSaleProducts;
        private Button buttonCancel;
        private Button buttonSave;
    }
}