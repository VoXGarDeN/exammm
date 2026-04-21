using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using LibraryApp.Data;
using LibraryApp.Models;

namespace LibraryApp
{
    public partial class BookEditForm : Form
    {
        private Book _book;
        private int? _bookId;
        private List<Author> allAuthors;

        // Конструктор для добавления новой книги
        public BookEditForm()
        {
            InitializeComponent();
            _book = new Book();
            Text = "Добавление книги";
            LoadAuthors();

            // Показываем панель с количеством экземпляров
            panelInitialCopies.Visible = true;
            dtpAcquisitionDate.Value = DateTime.Today;
            nudInitialCopies.Value = 1;
        }

        // Конструктор для редактирования существующей
        public BookEditForm(int bookId)
        {
            InitializeComponent();
            _bookId = bookId;
            _book = DataStore.Data.Books.FirstOrDefault(b => b.BookID == bookId);
            if (_book == null) throw new Exception("Книга не найдена");
            Text = "Редактирование книги";
            LoadBookData();
            LoadAuthors();

            // Скрываем панель создания экземпляров
            panelInitialCopies.Visible = false;
        }

        private void LoadBookData()
        {
            txtTitle.Text = _book.Title;
            txtLibraryCode.Text = _book.LibraryCode;
            txtPublicationYear.Text = _book.PublicationYear?.ToString();
            txtPlace.Text = _book.PublicationPlace;
            txtPublisher.Text = _book.PublisherName;
            dtpAcquisitionDate.Value = _book.AcquisitionDate ?? DateTime.Today;
        }

        private void LoadAuthors()
        {
            allAuthors = DataStore.Data.Authors.OrderBy(a => a.LastName).ToList();
            clbAuthors.DataSource = allAuthors;
            clbAuthors.DisplayMember = "FullName";
            clbAuthors.ValueMember = "AuthorID";

            if (_book?.BookAuthors != null)
            {
                for (int i = 0; i < clbAuthors.Items.Count; i++)
                {
                    Author author = (Author)clbAuthors.Items[i];
                    if (_book.BookAuthors.Any(ba => ba.AuthorID == author.AuthorID))
                    {
                        clbAuthors.SetItemChecked(i, true);
                    }
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(txtTitle.Text) ||
                string.IsNullOrWhiteSpace(txtLibraryCode.Text))
            {
                MessageBox.Show("Название и библиотечный шифр обязательны!");
                return;
            }

            bool codeExists = DataStore.Data.Books.Any(b =>
                b.LibraryCode == txtLibraryCode.Text.Trim() && b.BookID != _book.BookID);
            if (codeExists)
            {
                MessageBox.Show("Книга с таким шифром уже существует!");
                return;
            }

            // Заполнение основных полей книги
            _book.Title = txtTitle.Text.Trim();
            _book.LibraryCode = txtLibraryCode.Text.Trim();
            _book.PublicationYear = string.IsNullOrEmpty(txtPublicationYear.Text)
                ? (int?)null
                : int.Parse(txtPublicationYear.Text);
            _book.PublicationPlace = txtPlace.Text.Trim();
            _book.PublisherName = txtPublisher.Text.Trim();
            _book.AcquisitionDate = dtpAcquisitionDate.Value.Date;

            // Обработка авторов
            var selectedAuthorIds = clbAuthors.CheckedItems.Cast<Author>().Select(a => a.AuthorID).ToList();

            if (_bookId == null) // Новая книга
            {
                _book.BookID = DataStore.Data.Books.Count > 0
                    ? DataStore.Data.Books.Max(b => b.BookID) + 1
                    : 1;
                DataStore.Data.Books.Add(_book);

                // Создаём экземпляры
                int copiesCount = (int)nudInitialCopies.Value;
                _book.TotalCopies = copiesCount;
                _book.AvailableCopies = copiesCount;

                int lastCopyId = DataStore.Data.BookCopies.Count > 0
                    ? DataStore.Data.BookCopies.Max(c => c.CopyID)
                    : 0;

                for (int i = 0; i < copiesCount; i++)
                {
                    var copy = new BookCopy
                    {
                        CopyID = ++lastCopyId,
                        BookID = _book.BookID,
                        InventoryNumber = GenerateInventoryNumber(_book.LibraryCode, i + 1),
                        Status = "В наличии",
                        AcquisitionDate = _book.AcquisitionDate.Value
                    };
                    DataStore.Data.BookCopies.Add(copy);
                }
            }
            else // Редактирование существующей
            {
                // Обновляем дату поступления у всех экземпляров
                if (_book.AcquisitionDate.HasValue)
                {
                    foreach (var copy in _book.BookCopies)
                    {
                        copy.AcquisitionDate = _book.AcquisitionDate.Value;
                    }
                }

                // Удаляем старые связи с авторами
                DataStore.Data.BookAuthors.RemoveAll(ba => ba.BookID == _book.BookID);
            }

            // Добавляем новые связи с авторами
            foreach (int authorId in selectedAuthorIds)
            {
                DataStore.Data.BookAuthors.Add(new BookAuthor { BookID = _book.BookID, AuthorID = authorId });
            }

            DataStore.Save();
            DialogResult = DialogResult.OK;
            Close();
        }

        private string GenerateInventoryNumber(string libraryCode, int index)
        {
            return $"{libraryCode}-{DateTime.Now:yyyyMMdd}-{index:D3}";
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void BookEditForm_Load(object sender, EventArgs e)
        {

        }
    }
}