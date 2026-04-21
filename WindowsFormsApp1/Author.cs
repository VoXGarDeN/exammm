using System.Collections.Generic;

namespace LibraryApp.Models
{
    public class Author
    {
        public int AuthorID { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string Patronymic { get; set; }

        public string FullName => $"{LastName} {FirstName} {Patronymic}".Trim();

        public List<BookAuthor> BookAuthors { get; set; } = new List<BookAuthor>();

        public override string ToString() => FullName;
    }
}