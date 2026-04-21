using System;
using System.Windows.Forms;

namespace LibraryApp
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnBooks_Click(object sender, EventArgs e)
        {
            using (var form = new BooksForm())
                form.ShowDialog();
        }

        private void btnAcquisition_Click(object sender, EventArgs e)
        {
            using (var form = new AcquisitionForm())
                form.ShowDialog();
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            using (var form = new AcquisitionReportForm())
                form.ShowDialog();
        }
    }
}