using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechCenter_main.Utils
{
    public class PaginationHelper
    {
        public int CurrentPage { get; private set; } = 1;
        public int PageSize { get; private set; }
        public int TotalRecords { get; private set; }

        private Label lblPagingInfo;
        private Button btnFirst, btnPrev, btnNext, btnLast;

        public PaginationHelper(
            Label lblPagingInfo,
            Button btnFirst, Button btnPrev,
            Button btnNext, Button btnLast,
            int defaultPageSize = 10)
        {
            this.lblPagingInfo = lblPagingInfo;
            this.btnFirst = btnFirst;
            this.btnPrev = btnPrev;
            this.btnNext = btnNext;
            this.btnLast = btnLast;

            this.PageSize = defaultPageSize;
        }

        public void Update(int totalRecords)
        {
            TotalRecords = totalRecords;
            UpdateDisplay();
        }

        public void Reset()
        {
            CurrentPage = 1;
            TotalRecords = 0;
            UpdateDisplay();
        }

        //public void SetPage(int page)
        //{
        //    int totalPages = GetTotalPages();
        //    if (page < 1) page = 1;
        //    if (page > totalPages) page = totalPages;

        //    CurrentPage = page;
        //    UpdateDisplay();
        //}
        public void SetPage(int page)
        {
            int totalPages = GetTotalPages();

            // Nếu không có trang nào -> luôn giữ CurrentPage = 1
            if (totalPages == 0)
            {
                CurrentPage = 1;
                UpdateDisplay();
                return;
            }

            if (page < 1) page = 1;
            if (page > totalPages) page = totalPages;

            CurrentPage = page;
            UpdateDisplay();
        }


        public void SetPageSize(int size)
        {
            PageSize = size;
            CurrentPage = 1;
            UpdateDisplay();
        }

        public void GoToFirst()
        {
            CurrentPage = 1;
            UpdateDisplay();
        }

        public void GoToPrev()
        {
            CurrentPage = Math.Max(1, CurrentPage - 1);
            UpdateDisplay();
        }

        public void GoToNext()
        {
            CurrentPage = Math.Min(GetTotalPages(), CurrentPage + 1);
            UpdateDisplay();
        }

        public void GoToLast()
        {
            CurrentPage = GetTotalPages();
            UpdateDisplay();
        }

        public int GetTotalPages()
        {
            return (int)Math.Ceiling((double)TotalRecords / PageSize);
        }

        private void UpdateDisplay()
        {
            if (TotalRecords == 0)
            {
                lblPagingInfo.Text = "Không có bản ghi nào.";
                btnFirst.Enabled = btnPrev.Enabled = false;
                btnNext.Enabled = btnLast.Enabled = false;
                return;
            }

            int start = (CurrentPage - 1) * PageSize + 1;
            int end = Math.Min(CurrentPage * PageSize, TotalRecords);

            lblPagingInfo.Text = $"Hiển thị các dòng từ {start} đến {end} trong {TotalRecords}";

            btnFirst.Enabled = btnPrev.Enabled = CurrentPage > 1;
            btnNext.Enabled = btnLast.Enabled = CurrentPage < GetTotalPages();
        }
    }
}
