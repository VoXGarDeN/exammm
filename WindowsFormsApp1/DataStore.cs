using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using LibraryApp.Models;
using Newtonsoft.Json;

namespace LibraryApp.Data
{
    public static class DataStore
    {
        private static string dataFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "library_data.json");

        public static LibraryData Data { get; private set; }

        static DataStore()
        {
            Load();
        }

        public static void Load()
        {
            if (File.Exists(dataFilePath))
            {
                string json = File.ReadAllText(dataFilePath);
                Data = JsonConvert.DeserializeObject<LibraryData>(json, new JsonSerializerSettings
                {
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                    PreserveReferencesHandling = PreserveReferencesHandling.Objects
                });
            }
            else
            {
                Data = CreateInitialData();
                Save();
            }

            RestoreReferences();
        }

        public static void Save()
        {
            string json = JsonConvert.SerializeObject(Data, Formatting.Indented, new JsonSerializerSettings
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                PreserveReferencesHandling = PreserveReferencesHandling.Objects
            });
            File.WriteAllText(dataFilePath, json);
        }

        private static void RestoreReferences()
        {
            // Восстановление связей BookAuthor
            foreach (var ba in Data.BookAuthors)
            {
                ba.Book = Data.Books.FirstOrDefault(b => b.BookID == ba.BookID);
                ba.Author = Data.Authors.FirstOrDefault(a => a.AuthorID == ba.AuthorID);
            }

            // Заполнение навигационных свойств в книгах
            foreach (var book in Data.Books)
            {
                book.BookAuthors = Data.BookAuthors.Where(ba => ba.BookID == book.BookID).ToList();
                book.BookCopies = Data.BookCopies.Where(bc => bc.BookID == book.BookID).ToList();
            }

            // Заполнение навигационных свойств в авторах
            foreach (var author in Data.Authors)
            {
                author.BookAuthors = Data.BookAuthors.Where(ba => ba.AuthorID == author.AuthorID).ToList();
            }

            // Восстановление связей в экземплярах
            foreach (var copy in Data.BookCopies)
            {
                copy.Book = Data.Books.FirstOrDefault(b => b.BookID == copy.BookID);
                copy.Loans = Data.Loans.Where(l => l.CopyID == copy.CopyID).ToList();
            }

            // Восстановление связей в выдачах
            foreach (var loan in Data.Loans)
            {
                loan.BookCopy = Data.BookCopies.FirstOrDefault(c => c.CopyID == loan.CopyID);
                loan.Reader = Data.Readers.FirstOrDefault(r => r.ReaderID == loan.ReaderID);
                loan.Fine = Data.Fines.FirstOrDefault(f => f.LoanID == loan.LoanID);
            }

            // Восстановление связей в читателях
            foreach (var reader in Data.Readers)
            {
                reader.Loans = Data.Loans.Where(l => l.ReaderID == reader.ReaderID).ToList();
                reader.Fines = Data.Fines.Where(f => f.ReaderID == reader.ReaderID).ToList();
            }

            // Восстановление связей в штрафах
            foreach (var fine in Data.Fines)
            {
                fine.Reader = Data.Readers.FirstOrDefault(r => r.ReaderID == fine.ReaderID);
                fine.Loan = Data.Loans.FirstOrDefault(l => l.LoanID == fine.LoanID);
            }
        }

        private static LibraryData CreateInitialData()
        {
            var data = new LibraryData();

            // ---------- Авторы ----------
            var author1 = new Author { AuthorID = 1, LastName = "Толстой", FirstName = "Лев", Patronymic = "Николаевич" };
            var author2 = new Author { AuthorID = 2, LastName = "Достоевский", FirstName = "Фёдор", Patronymic = "Михайлович" };
            var author3 = new Author { AuthorID = 3, LastName = "Пушкин", FirstName = "Александр", Patronymic = "Сергеевич" };
            var author4 = new Author { AuthorID = 4, LastName = "Булгаков", FirstName = "Михаил", Patronymic = "Афанасьевич" };
            data.Authors.AddRange(new[] { author1, author2, author3, author4 });

            // ---------- Книги ----------
            var book1 = new Book
            {
                BookID = 1,
                Title = "Война и мир",
                LibraryCode = "Т-01",
                PublicationYear = 1869,
                PublicationPlace = "Москва",
                PublisherName = "Русский вестник",
                TotalCopies = 3,
                AvailableCopies = 2
            };
            var book2 = new Book
            {
                BookID = 2,
                Title = "Преступление и наказание",
                LibraryCode = "Д-01",
                PublicationYear = 1866,
                PublicationPlace = "Санкт-Петербург",
                PublisherName = "Русский вестник",
                TotalCopies = 2,
                AvailableCopies = 2
            };
            var book3 = new Book
            {
                BookID = 3,
                Title = "Евгений Онегин",
                LibraryCode = "П-01",
                PublicationYear = 1833,
                PublicationPlace = "Санкт-Петербург",
                PublisherName = "Типография Департамента народного просвещения",
                TotalCopies = 4,
                AvailableCopies = 4
            };
            var book4 = new Book
            {
                BookID = 4,
                Title = "Мастер и Маргарита",
                LibraryCode = "Б-01",
                PublicationYear = 1967,
                PublicationPlace = "Москва",
                PublisherName = "Художественная литература",
                TotalCopies = 2,
                AvailableCopies = 1
            };
            data.Books.AddRange(new[] { book1, book2, book3, book4 });

            // Связи книг с авторами
            data.BookAuthors.Add(new BookAuthor { BookID = 1, AuthorID = 1 });
            data.BookAuthors.Add(new BookAuthor { BookID = 2, AuthorID = 2 });
            data.BookAuthors.Add(new BookAuthor { BookID = 3, AuthorID = 3 });
            data.BookAuthors.Add(new BookAuthor { BookID = 4, AuthorID = 4 });

            // ---------- Экземпляры ----------
            int copyId = 1;
            // Для каждой книги создаём экземпляры с разными датами (в пределах последнего года)
            foreach (var book in data.Books)
            {
                for (int i = 0; i < book.TotalCopies; i++)
                {
                    data.BookCopies.Add(new BookCopy
                    {
                        CopyID = copyId++,
                        BookID = book.BookID,
                        InventoryNumber = $"{book.LibraryCode}-{i + 1:D3}",
                        Status = "В наличии",
                        AcquisitionDate = DateTime.Today.AddDays(-new Random().Next(30, 365))
                    });
                }
            }

            // Устанавливаем дату поступления книги как минимальную дату её экземпляров
            foreach (var book in data.Books)
            {
                var copies = data.BookCopies.Where(c => c.BookID == book.BookID);
                if (copies.Any())
                    book.AcquisitionDate = copies.Min(c => c.AcquisitionDate);
            }

            // ---------- Читатели ----------
            var reader1 = new Reader
            {
                ReaderID = 1,
                LastName = "Иванов",
                FirstName = "Иван",
                Patronymic = "Иванович",
                TicketNumber = "ЧБ-0001",
                TicketIssueDate = DateTime.Today.AddYears(-1),
                LastReregistration = DateTime.Today.AddMonths(-2)
            };
            var reader2 = new Reader
            {
                ReaderID = 2,
                LastName = "Петрова",
                FirstName = "Анна",
                Patronymic = "Сергеевна",
                TicketNumber = "ЧБ-0002",
                TicketIssueDate = DateTime.Today.AddMonths(-6),
                LastReregistration = DateTime.Today.AddMonths(-1)
            };
            data.Readers.AddRange(new[] { reader1, reader2 });

            // ---------- Выдачи ----------
            var loan1 = new Loan
            {
                LoanID = 1,
                CopyID = 1, // первый экземпляр "Войны и мира"
                ReaderID = 1,
                IssueDate = DateTime.Today.AddDays(-10),
                DueDate = DateTime.Today.AddDays(20),
                ReturnDate = null,
                IsReturned = false
            };
            data.Loans.Add(loan1);

            // Меняем статус выданного экземпляра и количество доступных
            data.BookCopies.First(c => c.CopyID == 1).Status = "Выдана";
            book1.AvailableCopies--;

            // ---------- Штрафы ----------
            data.Fines.Add(new Fine
            {
                FineID = 1,
                ReaderID = 1,
                LoanID = 1,
                Amount = 150.00m,
                Reason = "Просрочка возврата книги",
                IsPaid = false,
                IssueDate = DateTime.Today.AddDays(-2)
            });

            return data;
        }
    }

    public class LibraryData
    {
        public List<Reader> Readers { get; set; } = new List<Reader>();
        public List<Author> Authors { get; set; } = new List<Author>();
        public List<Book> Books { get; set; } = new List<Book>();
        public List<BookAuthor> BookAuthors { get; set; } = new List<BookAuthor>();
        public List<BookCopy> BookCopies { get; set; } = new List<BookCopy>();
        public List<Loan> Loans { get; set; } = new List<Loan>();
        public List<Fine> Fines { get; set; } = new List<Fine>();
    }
}