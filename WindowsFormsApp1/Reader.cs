using System;
using System.Collections.Generic;

namespace LibraryApp.Models
{
    public class Reader
    {
        public int ReaderID { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string Patronymic { get; set; }
        public string TicketNumber { get; set; }
        public DateTime TicketIssueDate { get; set; }
        public DateTime LastReregistration { get; set; }

        public string FullName => $"{LastName} {FirstName} {Patronymic}".Trim();

        public List<Loan> Loans { get; set; } = new List<Loan>();
        public List<Fine> Fines { get; set; } = new List<Fine>();
    }
}