using System;
using System.Linq;
using System.Windows.Forms;
using LibraryApp.Data;

namespace LibraryApp
{
    public partial class AcquisitionReportForm : Form
    {
        public AcquisitionReportForm()
        {
            InitializeComponent();
            dtpStart.Value = DateTime.Today.AddMonths(-1);
            dtpEnd.Value = DateTime.Today;
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            DateTime start = dtpStart.Value.Date;
            DateTime end = dtpEnd.Value.Date.AddDays(1).AddSeconds(-1);

            var query = from copy in DataStore.Data.BookCopies
                        join book in DataStore.Data.Books on copy.BookID equals book.BookID
                        where copy.AcquisitionDate >= start && copy.AcquisitionDate <= end
                        group new { copy, book } by new { book.BookID, book.Title, book.LibraryCode } into g
                        select new
                        {
                            g.Key.BookID,
                            g.Key.Title,
                            g.Key.LibraryCode,
                            Count = g.Count(),
                            FirstDate = g.Min(x => x.copy.AcquisitionDate),
                            LastDate = g.Max(x => x.copy.AcquisitionDate)
                        };

            dgvReport.DataSource = query.ToList();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void AcquisitionReportForm_Load(object sender, EventArgs e)
        {

        }
    }
}