using System;
using System.Linq;
using System.Windows.Forms;
using LibraryApp.Data;
using LibraryApp.Models;

namespace LibraryApp
{
    public partial class AcquisitionForm : Form
    {
        private int? _selectedBookId = null;
        private Book _selectedBook = null;

        public AcquisitionForm()
        {
            InitializeComponent();
            dtpAcquisitionDate.Value = DateTime.Today;
        }

        private void btnSelectBook_Click(object sender, EventArgs e)
        {
            using (var form = new SelectBookForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    _selectedBook = form.SelectedBook;
                    _selectedBookId = _selectedBook.BookID;
                    txtBookTitle.Text = _selectedBook.Title;
                    txtLibraryCode.Text = _selectedBook.LibraryCode;
                }
            }
        }

        private void btnAddNewBook_Click(object sender, EventArgs e)
        {
            using (var form = new BookEditForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    // После добавления книги получаем её ID (последний добавленный)
                    int newId = DataStore.Data.Books.Max(b => b.BookID);
                    _selectedBook = DataStore.Data.Books.First(b => b.BookID == newId);
                    _selectedBookId = newId;
                    txtBookTitle.Text = _selectedBook.Title;
                    txtLibraryCode.Text = _selectedBook.LibraryCode;
                    MessageBox.Show("Новая книга добавлена в каталог.");
                }
            }
        }

        private void btnAddCopies_Click(object sender, EventArgs e)
        {
            if (!_selectedBookId.HasValue)
            {
                MessageBox.Show("Сначала выберите или добавьте книгу!");
                return;
            }

            int quantity = (int)nudQuantity.Value;
            if (quantity <= 0) return;

            var book = DataStore.Data.Books.FirstOrDefault(b => b.BookID == _selectedBookId);
            if (book == null) return;

            DateTime acqDate = dtpAcquisitionDate.Value;

            // Генерация инвентарных номеров
            int lastCopyId = DataStore.Data.BookCopies.Count > 0 ? DataStore.Data.BookCopies.Max(c => c.CopyID) : 0;
            for (int i = 0; i < quantity; i++)
            {
                string invNumber = GenerateInventoryNumber(book.LibraryCode);
                var copy = new BookCopy
                {
                    CopyID = ++lastCopyId,
                    BookID = book.BookID,
                    InventoryNumber = invNumber,
                    Status = "В наличии",
                    AcquisitionDate = acqDate
                };
                DataStore.Data.BookCopies.Add(copy);
            }

            // Обновление счётчиков книги
            book.TotalCopies += quantity;
            book.AvailableCopies += quantity;

            DataStore.Save();

            MessageBox.Show($"Добавлено {quantity} экземпляров.");
            // Очистка для следующего ввода
            _selectedBookId = null;
            _selectedBook = null;
            txtBookTitle.Clear();
            txtLibraryCode.Clear();
            nudQuantity.Value = 1;
        }

        private string GenerateInventoryNumber(string libraryCode)
        {
            // Простая реализация: шифр + дата + случайное число
            Random rnd = new Random();
            return $"{libraryCode}-{DateTime.Now:yyyyMMdd}-{rnd.Next(1000, 9999)}";
        }

        private void AcquisitionForm_Load(object sender, EventArgs e)
        {

        }
    }
}