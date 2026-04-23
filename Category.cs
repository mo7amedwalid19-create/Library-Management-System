using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_management_System
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }

        // علاقة Many-to-Many مع الجدول الوسيط
        public List<BookCategory> BookCategories { get; set; } = new();
    }
}
