using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_management_System.Services
{
    internal class BookService
    {
        private readonly AppDBContext _context;
        public BookService(AppDBContext context)

        {  _context = context; }

        public void  AddBulkBook (List<Book> books)
        {
            if ( books ==null || !books.Any()  ) { return; }
            _context.AddRange(books);
            _context.SaveChanges();
            Console.WriteLine("Success Operation ");
            
             
        }
        public void AddBulkBook(Book singleBook)
        {
            if (singleBook == null) return;

            // بنحول الكتاب الواحد للستة ونبعته للميثود الأساسية
            var list = new List<Book> { singleBook };
            AddBulkBook(list);
        }



    }
}
