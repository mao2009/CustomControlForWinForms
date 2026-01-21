using System;
using System.Windows.Forms;

namespace CustomControlForWinForms
{

    public delegate void EventPagingHandler(EventArgs e);

    public partial class Paging : UserControl
    {
        public Paging()
        {
            InitializeComponent();
        }

        public event EventPagingHandler EventPaging;

        #region public
        const int defaultPageSize = 1;
        private int _pageSize = defaultPageSize;

        /// <summary>
        /// １ページのレコード数
        /// </summary>
        public int PageSize
        {
            get
            {
                return _pageSize;
            }
            set
            {
                if (value > 0)
                {
                    _pageSize = value;
                }
                else
                {
                    _pageSize = defaultPageSize;
                }
                this.comboPageSize.Text = _pageSize.ToString() + "件";
            }
        }

        private int _currentPage = 1;

        /// <summary>
        /// ページ
        /// </summary>
        public int CurrentPage
        {
            get
            {
                return _currentPage;
            }
            set
            {
                if (value > 0)
                {
                    _currentPage = value;
                }
                else
                {
                    _currentPage = 1;
                }
            }
        }

        private int _totalCount = 0;
        /// <summary>
        /// レコード数
        /// </summary>
        public int TotalCount
        {
            get
            {
                return _totalCount;
            }
            set
            {
                if (value >= 0)
                {
                    _totalCount = value;
                }
                else
                {
                    _totalCount = 0;

                }
                CalculatePageCount();
                setButton();

            }
        }

        private int _pageCount = 0;

        /// <summary>
        /// ページ数
        /// </summary>
        public int PageCount
        {
            get
            {
                return _pageCount;
            }
            set
            {
                if (value >= 0)
                {
                    _pageCount = value;
                }
                else
                {
                    _pageCount = 0;
                }
                this.lblPageCount.Text = _pageCount + "";
            }
        }
        #endregion

        /// <summary>
        /// ページ数などを計算
        /// </summary>
        private void CalculatePageCount()
        {
            if (this.TotalCount > 0)
            {
                this.PageCount = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(this.TotalCount) / Convert.ToDouble(this.PageSize)));
                this.txtBoxCurPage.Text = this.CurrentPage + "";
                this.lblRecordRegion.Text = this.TotalCount + "件中  " + GetRecordRegion() + " 件目を表示";
            }
            else
            {
                this.PageCount = 0;
                this.txtBoxCurPage.Text = "";
                this.lblRecordRegion.Text = "";
            }
        }

        /// <summary>
        /// レコード行号を表示（例：1-100）
        /// </summary>
        /// <returns></returns>
        private string GetRecordRegion()
        {
            if (this.PageCount == 1)
            {
                return "1-" + this.TotalCount.ToString();
            }
            else
            {
                if (this.CurrentPage == 1)
                {
                    return "1-" + this.PageSize;
                }
                else if (this.CurrentPage == this.PageCount)
                {
                    return ((this.CurrentPage - 1) * this.PageSize + 1) + "-" + this.TotalCount;
                }
                else
                {
                    return ((this.CurrentPage - 1) * this.PageSize + 1) + "-" + this.CurrentPage * this.PageSize;
                }
            }
        }

        /// <summary>
        /// ページを変更
        /// </summary>
        public void Bind()
        {
            if (this.CurrentPage > this.PageCount)
            {
                this.CurrentPage = this.PageCount;
            }

            if (this.EventPaging != null)
            {
                this.EventPaging(new EventArgs());
            }
        }

        private void setButton()
        {
            if (this.PageCount == 1 || this.TotalCount == 0)
            {
                this.buttonFirst.Enabled = false;
                this.buttonPrev.Enabled = false;
                this.buttonNext.Enabled = false;
                this.buttonLast.Enabled = false;
                return;
            }

            if (this.CurrentPage == 1)
            {
                this.buttonFirst.Enabled = false;
                this.buttonPrev.Enabled = false;
            }
            else
            {
                this.buttonFirst.Enabled = true;
                this.buttonPrev.Enabled = true;
            }

            if (this.CurrentPage == this.PageCount)
            {
                this.buttonNext.Enabled = false;
                this.buttonLast.Enabled = false;
            }
            else
            {
                this.buttonNext.Enabled = true;
                this.buttonLast.Enabled = true;
            }

        }

        private void comboPageSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(comboPageSize.Text))
            {
                this.PageSize = defaultPageSize;
            }
            else
            {
                this.PageSize = Convert.ToInt32((comboPageSize.Text.Replace("件", "")));
            }
            this.CurrentPage = 1;
            this.Bind();
        }

        private void Paging_Load(object sender, EventArgs e)
        {
            this.comboPageSize.Items.AddRange(new string[] { "20件", "50件", "100件" });
            this.comboPageSize.SelectedItem = "100件";
        }

        private void txtBoxCurPage_KeyPress(object sender, KeyPressEventArgs e)
        {
            //Utilites.textBoxNumberOnly(sender, e, true);
        }

        private void txtBoxCurPage_TextChanged(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(txtBoxCurPage.Text) || PageCount == 0)
            {
                return;
            }
            else
            {
                int newCurPage = Convert.ToInt32(txtBoxCurPage.Text);

                if (newCurPage == this.CurrentPage)
                {
                    return;
                }
                else if (newCurPage == 0 || newCurPage > this.PageCount)
                {
                    MessageBox.Show("ページ数を正しく入力してください", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtBoxCurPage.Text = this.CurrentPage.ToString();
                }
                else
                {
                    this.CurrentPage = newCurPage;
                    this.Bind();
                }
            }
        }

        private void txtBoxCurPage_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtBoxCurPage.Text) && this.PageCount != 0)
            {
                txtBoxCurPage.Text = this.CurrentPage.ToString();
            }
        }

        private void buttonFirst_Click(object sender, EventArgs e)
        {
            this.CurrentPage = 1;
            this.Bind();
        }

        private void buttonPrev_Click(object sender, EventArgs e)
        {
            this.CurrentPage -= 1;
            this.Bind();
        }

        private void buttonNext_Click(object sender, EventArgs e)
        {
            this.CurrentPage += 1;
            this.Bind();
        }

        private void buttonLast_Click(object sender, EventArgs e)
        {
            this.CurrentPage = this.PageCount;
            this.Bind();
        }

    }
}
