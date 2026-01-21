namespace CustomControlDemo
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.customDataGridView1 = new CustomControlForWinForms.CustomDataGridView();
            this.pagingControl = new CustomControlForWinForms.Paging();
            this.numberTextBox1 = new CustomControlForWinForms.NumberTextBox();
            this.customTextBox1 = new CustomControlForWinForms.CustomTextBox();
            this.borderedComboBox1 = new CustomControlForWinForms.BorderedComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnCheckValue = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.customDataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // customDataGridView1
            // 
            this.customDataGridView1.AllowSort = true;
            this.customDataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.customDataGridView1.Location = new System.Drawing.Point(12, 180);
            this.customDataGridView1.Name = "customDataGridView1";
            this.customDataGridView1.RowTemplate.Height = 21;
            this.customDataGridView1.Size = new System.Drawing.Size(760, 240);
            this.customDataGridView1.TabIndex = 0;
            // 
            // pagingControl
            // 
            this.pagingControl.AutoSize = true;
            this.pagingControl.CurrentPage = 1;
            this.pagingControl.Location = new System.Drawing.Point(12, 430);
            this.pagingControl.Name = "pagingControl";
            this.pagingControl.PageCount = 0;
            this.pagingControl.PageSize = 1;
            this.pagingControl.Size = new System.Drawing.Size(760, 46);
            this.pagingControl.TabIndex = 1;
            this.pagingControl.TotalCount = 0;
            // 
            // numberTextBox1
            // 
            this.numberTextBox1.AllowNegative = true;
            this.numberTextBox1.IsDecimal = true;
            this.numberTextBox1.Location = new System.Drawing.Point(130, 20);
            this.numberTextBox1.Name = "numberTextBox1";
            this.numberTextBox1.Size = new System.Drawing.Size(150, 19);
            this.numberTextBox1.TabIndex = 2;
            // 
            // customTextBox1
            // 
            this.customTextBox1.Location = new System.Drawing.Point(130, 50);
            this.customTextBox1.Name = "customTextBox1";
            this.customTextBox1.PlaceholderText = "ここに入力してください...";
            this.customTextBox1.Size = new System.Drawing.Size(150, 19);
            this.customTextBox1.TabIndex = 3;
            // 
            // borderedComboBox1
            // 
            this.borderedComboBox1.BorderColor = System.Drawing.Color.Blue;
            this.borderedComboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.borderedComboBox1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.borderedComboBox1.FormattingEnabled = true;
            this.borderedComboBox1.Items.AddRange(new object[] { "オプションA", "オプションB", "オプションC" });
            this.borderedComboBox1.Location = new System.Drawing.Point(130, 80);
            this.borderedComboBox1.Name = "borderedComboBox1";
            this.borderedComboBox1.Size = new System.Drawing.Size(150, 20);
            this.borderedComboBox1.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(104, 12);
            this.label1.TabIndex = 5;
            this.label1.Text = "数値(負数/小可):";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 53);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(84, 12);
            this.label2.TabIndex = 6;
            this.label2.Text = "プレースホルダー:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 83);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(73, 12);
            this.label3.TabIndex = 7;
            this.label3.Text = "枠線付きコンボ:";
            // 
            // btnCheckValue
            // 
            this.btnCheckValue.Location = new System.Drawing.Point(130, 110);
            this.btnCheckValue.Name = "btnCheckValue";
            this.btnCheckValue.Size = new System.Drawing.Size(150, 23);
            this.btnCheckValue.TabIndex = 8;
            this.btnCheckValue.Text = "入力値を確認";
            this.btnCheckValue.UseVisualStyleBackColor = true;
            this.btnCheckValue.Click += new System.EventHandler(this.btnCheckValue_Click);
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(784, 491);
            this.Controls.Add(this.btnCheckValue);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.borderedComboBox1);
            this.Controls.Add(this.customTextBox1);
            this.Controls.Add(this.numberTextBox1);
            this.Controls.Add(this.pagingControl);
            this.Controls.Add(this.customDataGridView1);
            this.Name = "MainForm";
            this.Text = "Custom Controls Demo";
            ((System.ComponentModel.ISupportInitialize)(this.customDataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private CustomControlForWinForms.CustomDataGridView customDataGridView1;
        private CustomControlForWinForms.Paging pagingControl;
        private CustomControlForWinForms.NumberTextBox numberTextBox1;
        private CustomControlForWinForms.CustomTextBox customTextBox1;
        private CustomControlForWinForms.BorderedComboBox borderedComboBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnCheckValue;
    }
}