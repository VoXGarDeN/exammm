using System;
using System.Collections.Generic;

namespace LibraryApp.Models
{
    public class BookCopy
    {
        public int CopyID { get; set; }
        public int BookID { get; set; }
        public string InventoryNumber { get; set; }
        public string Status { get; set; } // "В наличии", "Выдана", "Списана"
        public DateTime AcquisitionDate { get; set; }

        public Book Book { get; set; }
        public List<Loan> Loans { get; set; } = new List<Loan>();
    }
}