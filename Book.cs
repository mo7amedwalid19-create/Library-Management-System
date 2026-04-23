using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_management_System
{
    public  class Book  
    {
        public int Id {  get; set; }//Primary Key 
        
        public string Title { get; set; }
         
        public int AuthorId { get; set; }
        public Author Author { get; set; }

         
        public List<BookCategory> BookCategories { get; set; } = new();

        public int PublicationYear {  get; set; } 
        public string ISBN { get; set; }
        public int AvailableCopies { get; set; }
        public int TotalCopies { get; set; }

        public ICollection<BorrowingTransaction> borrowingTransactions  { get; set; }





    }
}
