using System;

namespace LibraryApp.Models
{
    public class Loan
    {
        public int LoanID { get; set; }
        public int CopyID { get; set; }
        public int ReaderID { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public bool IsReturned { get; set; }

        public BookCopy BookCopy { get; set; }
        public Reader Reader { get; set; }
        public Fine Fine { get; set; }
    }
}