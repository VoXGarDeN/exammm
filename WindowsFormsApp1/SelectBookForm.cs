using System;
using System.Linq;
using System.Windows.Forms;
using LibraryApp.Data;
using LibraryApp.Models;

namespace LibraryApp
{
    public partial class SelectBookForm : Form
    {
        public Book SelectedBook { get; private set; }

        public SelectBookForm()
        {
            InitializeComponent();
            LoadBooks();
        }

        private void LoadBooks()
        {
            dgvBooks.DataSource = DataStore.Data.Books.ToList();

            // Скрываем ненужные столбцы с проверкой
            string[] columnsToHide = { "BookID", "BookAuthors", "BookCopies" };
            foreach (string col in columnsToHide)
            {
                if (dgvBooks.Columns.Contains(col))
                    dgvBooks.Columns[col].Visible = false;
            }

            dgvBooks.ReadOnly = true;
            dgvBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (dgvBooks.CurrentRow != null)
            {
                SelectedBook = (Book)dgvBooks.CurrentRow.DataBoundItem;
                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private void SelectBookForm_Load(object sender, EventArgs e)
        {

        }
    }
}