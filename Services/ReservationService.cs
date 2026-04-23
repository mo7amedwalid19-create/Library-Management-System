using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_management_System.Services
{
    internal class ReservationService
    {
        private readonly AppDBContext _context;
        public ReservationService(AppDBContext context )
        {
            _context = context;
        } 
        public void ReserveBook (string Memeber , int bookId )
        {
            var bookfound = _context.Books.FirstOrDefault(r=>r.Id == bookId);
            if (bookfound == null)
            {
                Console.WriteLine("not found book");
                return;

            }
            var reservations = new Reservation { MemberName = Memeber ,BookId = bookId};
            _context.Reservations. Add( reservations );
            //_context.SaveChanges();

        }
          
        
    }
}
