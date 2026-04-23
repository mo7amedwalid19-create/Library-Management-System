using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_management_System.Services
{
    internal class AuthorService
    {
          private readonly AppDBContext _context;

        // 2. الـ Constructor
        // ده اللي "بيستلم" النسخة من الـ Main ويحطها في التعريف اللي فوق
                      public AuthorService(AppDBContext context)
                           {
                                  _context = context;
                           }
        // 1. بندور على ال
        public void SoftDeleteAuthor(int authorId)
        { 
        var author = _context.Authors.FirstOrDefault(a => a.Id == authorId);

            if (author != null)
            {
                // 2. بدل ما نمسحه نهائياً، بنرفع "اليافطة" بس
                author.IsDeleted = true;

                // 3. بنسمع التعديل في الداتابيز
                _context.SaveChanges();

                Console.WriteLine($"Author '{author.Name}' has been deleted successfully (Softly).");
            }
            else
            {
                Console.WriteLine("Error: Author not found!");
            }

        }
        //public void AddAuthor(int id, string name)
        //{
        //    if (!_context.Authors.Any(a => a.Id == id))
        //    {
        //        _context.Authors.Add(new Author { Id = id, Name = name });
        //        _context.SaveChanges();
        //        Console.WriteLine($"✅ Author '{name}' added successfully.");
        //    }
        //}

    }
}
