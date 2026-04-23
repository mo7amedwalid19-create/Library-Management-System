using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_management_System
{
    public class Reservation
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public Book Book { get; set; }

        public string MemberName { get; set; } // الشخص اللي حجز
        public DateTime ReservationDate { get; set; } = DateTime.Now;

        // حالة الحجز (هل لسه مستني ولا الكتاب جاله؟)
        public bool IsActive { get; set; } = true;
    }
}
