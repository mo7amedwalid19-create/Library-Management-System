using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_management_System
{
  public  class BorrowingTransaction
    {
        public int Id { get; set; }
        public int MemberId { get; set; }
        public int BookId { get; set; }
        public Member Member { get; set; }
        public Book Book { get; set; }
        public DateTime Dateborrow {  get; set; }
        public DateTime ? DateReturn { get; set; }
        public decimal  Late_fees { get; set; } = 0;



    }
}
