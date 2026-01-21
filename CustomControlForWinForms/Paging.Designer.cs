using System.Windows.Forms;

namespace CustomControlForWinForms
{
    partial class Paging
    {
        /// <summary> 
        /// 必要なデザイナー変数です。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 使用中のリソースをすべてクリーンアップします。
        /// </summary>
        /// <param name="disposing">マネージド リソースを破棄する場合は true を指定し、その他の場合は false を指定します。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region コンポーネント デザイナーで生成されたコード

        /// <summary> 
        /// デザイナー サポートに必要なメソッドです。このメソッドの内容を 
        /// コード エディターで変更しないでください。
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.lblPageCount = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblRecordRegion = new System.Windows.Forms.Label();
            this.buttonFirst = new System.Windows.Forms.Button();
            this.buttonPrev = new System.Windows.Forms.Button();
            this.buttonLast = new System.Windows.Forms.Button();
            this.buttonNext = new System.Windows.Forms.Button();
            this.txtBoxCurPage = new CustomControlForWinForms.NumberTextBox();
            this.comboPageSize = new CustomControlForWinForms.BorderedComboBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("MS UI Gothic", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.label1.Location = new System.Drawing.Point(2, 13);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(57, 19);
            this.label1.TabIndex = 1;
            this.label1.Text = "表示：";
            // 
            // lblPageCount
            // 
            this.lblPageCount.AutoSize = true;
            this.lblPageCount.Font = new System.Drawing.Font("MS UI Gothic", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.lblPageCount.Location = new System.Drawing.Point(355, 14);
            this.lblPageCount.Margin = new System.Windows.Forms.Padding(0);
            this.lblPageCount.Name = "lblPageCount";
            this.lblPageCount.Size = new System.Drawing.Size(49, 19);
            this.lblPageCount.TabIndex = 8;
            this.lblPageCount.Text = "9999";
            this.lblPageCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("MS UI Gothic", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.label5.Location = new System.Drawing.Point(300, 13);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(19, 19);
            this.label5.TabIndex = 11;
            this.label5.Text = "/";
            // 
            // lblRecordRegion
            // 
            this.lblRecordRegion.AutoSize = true;
            this.lblRecordRegion.BackColor = System.Drawing.Color.Transparent;
            this.lblRecordRegion.Font = new System.Drawing.Font("MS UI Gothic", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.lblRecordRegion.Location = new System.Drawing.Point(527, 13);
            this.lblRecordRegion.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblRecordRegion.Name = "lblRecordRegion";
            this.lblRecordRegion.Size = new System.Drawing.Size(273, 19);
            this.lblRecordRegion.TabIndex = 7;
            this.lblRecordRegion.Text = "○○件中 ○○-○○ 件目を表示";
            // 
            // buttonFirst
            // 
            this.buttonFirst.Font = new System.Drawing.Font("MS UI Gothic", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.buttonFirst.Location = new System.Drawing.Point(162, 6);
            this.buttonFirst.Name = "buttonFirst";
            this.buttonFirst.Size = new System.Drawing.Size(40, 32);
            this.buttonFirst.TabIndex = 12;
            this.buttonFirst.Text = "|<";
            this.buttonFirst.UseVisualStyleBackColor = true;
            this.buttonFirst.Click += new System.EventHandler(this.buttonFirst_Click);
            // 
            // buttonPrev
            // 
            this.buttonPrev.Font = new System.Drawing.Font("MS UI Gothic", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.buttonPrev.Location = new System.Drawing.Point(208, 6);
            this.buttonPrev.Name = "buttonPrev";
            this.buttonPrev.Size = new System.Drawing.Size(36, 33);
            this.buttonPrev.TabIndex = 13;
            this.buttonPrev.Text = "<";
            this.buttonPrev.UseVisualStyleBackColor = true;
            this.buttonPrev.Click += new System.EventHandler(this.buttonPrev_Click);
            // 
            // buttonLast
            // 
            this.buttonLast.Font = new System.Drawing.Font("MS UI Gothic", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.buttonLast.Location = new System.Drawing.Point(460, 6);
            this.buttonLast.Name = "buttonLast";
            this.buttonLast.Size = new System.Drawing.Size(36, 32);
            this.buttonLast.TabIndex = 15;
            this.buttonLast.Text = ">|";
            this.buttonLast.UseVisualStyleBackColor = true;
            this.buttonLast.Click += new System.EventHandler(this.buttonLast_Click);
            // 
            // buttonNext
            // 
            this.buttonNext.Font = new System.Drawing.Font("MS UI Gothic", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.buttonNext.Location = new System.Drawing.Point(421, 7);
            this.buttonNext.Name = "buttonNext";
            this.buttonNext.Size = new System.Drawing.Size(33, 32);
            this.buttonNext.TabIndex = 14;
            this.buttonNext.Text = ">";
            this.buttonNext.UseVisualStyleBackColor = true;
            this.buttonNext.Click += new System.EventHandler(this.buttonNext_Click);
            // 
            // txtBoxCurPage
            // 
            this.txtBoxCurPage.AllowNegative = false;
            this.txtBoxCurPage.EnableEnterAsTab = true;
            this.txtBoxCurPage.Font = new System.Drawing.Font("MS UI Gothic", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.txtBoxCurPage.ImeMode = System.Windows.Forms.ImeMode.Disable;
            this.txtBoxCurPage.IsDecimal = false;
            this.txtBoxCurPage.Location = new System.Drawing.Point(249, 11);
            this.txtBoxCurPage.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.txtBoxCurPage.MaxLength = 4;
            this.txtBoxCurPage.Name = "txtBoxCurPage";
            this.txtBoxCurPage.Size = new System.Drawing.Size(47, 26);
            this.txtBoxCurPage.Suggest = null;
            this.txtBoxCurPage.TabIndex = 4;
            this.txtBoxCurPage.Text = "9999";
            this.txtBoxCurPage.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtBoxCurPage.TextChanged += new System.EventHandler(this.txtBoxCurPage_TextChanged);
            this.txtBoxCurPage.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtBoxCurPage_KeyPress);
            this.txtBoxCurPage.Leave += new System.EventHandler(this.txtBoxCurPage_Leave);
            // 
            // comboPageSize
            // 
            this.comboPageSize.BorderColor = System.Drawing.SystemColors.ControlText;
            this.comboPageSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboPageSize.EnableEnterAsTab = true;
            this.comboPageSize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.comboPageSize.Font = new System.Drawing.Font("MS UI Gothic", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.comboPageSize.FormattingEnabled = true;
            this.comboPageSize.Location = new System.Drawing.Point(84, 7);
            this.comboPageSize.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.comboPageSize.Name = "comboPageSize";
            this.comboPageSize.Size = new System.Drawing.Size(73, 27);
            this.comboPageSize.TabIndex = 0;
            this.comboPageSize.SelectedIndexChanged += new System.EventHandler(this.comboPageSize_SelectedIndexChanged);
            // 
            // Paging
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.buttonLast);
            this.Controls.Add(this.buttonNext);
            this.Controls.Add(this.buttonPrev);
            this.Controls.Add(this.buttonFirst);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lblPageCount);
            this.Controls.Add(this.lblRecordRegion);
            this.Controls.Add(this.txtBoxCurPage);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.comboPageSize);
            this.Margin = new System.Windows.Forms.Padding(0);
            this.Name = "Paging";
            this.Size = new System.Drawing.Size(812, 46);
            this.Load += new System.EventHandler(this.Paging_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private BorderedComboBox comboPageSize;
        private Label label1;
        private NumberTextBox txtBoxCurPage;
        private Label lblPageCount;
        private Label label5;
        private Label lblRecordRegion;
        private Button buttonFirst;
        private Button buttonPrev;
        private Button buttonLast;
        private Button buttonNext;
    }
}
