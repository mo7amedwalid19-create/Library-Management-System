using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_management_System
{
    public class Author
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Biography { get; set; } // السيرة الذاتية للمؤلف
        public int BirthYear { get; set; }   // سنة الميلاد

        public bool IsDeleted { get; set; } // للـ Soft Delete المطلوب في ليفيل 5

        // One-to-Many: المؤلف الواحد يقدر يكتب كتب كتير
        public List<Book> Books { get; set; } = new();

    }
}
