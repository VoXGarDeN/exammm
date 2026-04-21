using System;
using System.Collections.Generic;
using System.Linq;

namespace LibraryApp.Models
{
    public class Book
    {
        public int BookID { get; set; }
        public string Title { get; set; }
        public string LibraryCode { get; set; }
        public int? PublicationYear { get; set; }
        public string PublicationPlace { get; set; }
        public string PublisherName { get; set; }
        public int TotalCopies { get; set; }
        public int AvailableCopies { get; set; }

        // Дата поступления (первой партии или общая для всех экземпляров)
        public DateTime? AcquisitionDate { get; set; }

        public List<BookAuthor> BookAuthors { get; set; } = new List<BookAuthor>();
        public List<BookCopy> BookCopies { get; set; } = new List<BookCopy>();

        public string AuthorsList => string.Join(", ", BookAuthors.Select(ba => ba.Author?.FullName ?? "").Where(s => !string.IsNullOrEmpty(s)));
    }
}