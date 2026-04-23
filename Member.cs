using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_management_System
{
   public class Member
    {

        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string ?PhoneNumber { get; set; }
        public DateTime MembershipDate { get; set; }
       public ICollection <BorrowingTransaction> borrowingTransactions { get; set; }


          


    }
}
