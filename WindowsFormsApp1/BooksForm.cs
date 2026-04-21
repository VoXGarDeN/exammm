using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using LibraryApp.Data;
using LibraryApp.Models;

namespace LibraryApp
{
    public partial class BooksForm : Form
    {
        private BindingSource bsBooks = new BindingSource();

        public BooksForm()
        {
            InitializeComponent();
            LoadData();
            SetupDataGridView();
        }

        private void LoadData(string searchText = null)
        {
            var query = DataStore.Data.Books.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                query = query.Where(b =>
                    b.Title.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    b.LibraryCode.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    b.BookAuthors.Any(ba => ba.Author?.FullName.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0)
                );
            }

            bsBooks.DataSource = query.ToList();
            dgvBooks.DataSource = bsBooks;

            // Скрываем системные столбцы с проверкой наличия
            string[] systemColumns = { "BookID", "BookAuthors", "BookCopies" };
            foreach (string colName in systemColumns)
            {
                if (dgvBooks.Columns.Contains(colName))
                    dgvBooks.Columns[colName].Visible = false;
            }

            // Добавляем столбец с авторами, если его ещё нет
            if (!dgvBooks.Columns.Contains("AuthorsList"))
            {
                DataGridViewTextBoxColumn authorsCol = new DataGridViewTextBoxColumn
                {
                    Name = "AuthorsList",
                    HeaderText = "Авторы",
                    DataPropertyName = "AuthorsList",
                    ReadOnly = true
                };
                dgvBooks.Columns.Add(authorsCol);
            }

            // Настройка отображения даты поступления
            if (dgvBooks.Columns.Contains("AcquisitionDate"))
            {
                dgvBooks.Columns["AcquisitionDate"].HeaderText = "Дата поступления";
                dgvBooks.Columns["AcquisitionDate"].DefaultCellStyle.Format = "dd.MM.yyyy";
            }
        }

        private void SetupDataGridView()
        {
            dgvBooks.AutoGenerateColumns = true;
            dgvBooks.ReadOnly = true;
            dgvBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBooks.MultiSelect = false;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadData(txtSearch.Text.Trim());
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadData();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var form = new BookEditForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    DataStore.Save();
                    LoadData();
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (bsBooks.Current == null) return;
            Book selectedBook = (Book)bsBooks.Current;

            using (var form = new BookEditForm(selectedBook.BookID))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    DataStore.Save();
                    LoadData();
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (bsBooks.Current == null) return;
            Book selectedBook = (Book)bsBooks.Current;

            if (MessageBox.Show("Удалить книгу и все её экземпляры?", "Подтверждение",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                DataStore.Data.Books.Remove(selectedBook);
                DataStore.Data.BookAuthors.RemoveAll(ba => ba.BookID == selectedBook.BookID);
                DataStore.Data.BookCopies.RemoveAll(bc => bc.BookID == selectedBook.BookID);
                DataStore.Save();
                LoadData();
            }
        }

     

        private void BooksForm_Load(object sender, EventArgs e)
        {

        }
    }
}