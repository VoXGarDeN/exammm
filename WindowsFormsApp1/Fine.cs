using System;

namespace LibraryApp.Models
{
    public class Fine
    {
        public int FineID { get; set; }
        public int ReaderID { get; set; }
        public int? LoanID { get; set; }
        public decimal Amount { get; set; }
        public string Reason { get; set; }
        public bool IsPaid { get; set; }
        public DateTime IssueDate { get; set; }

        public Reader Reader { get; set; }
        public Loan Loan { get; set; }
    }
}