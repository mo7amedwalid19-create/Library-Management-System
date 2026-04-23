using Library_management_System.Services;
using Microsoft.EntityFrameworkCore;
using System.Numerics;
using System.Xml.Schema;

namespace Library_management_System
{
    internal class Program
    {
       
        static void Main(string[] args)
        {
            // استخدام using عشان نضمن قفل الاتصال بالداتابيز صح
            using (var context = new AppDBContext())
            {
                // سطر أمان: لو الداتابيز مش موجودة بيكريتها
                context.Database.EnsureCreated();

                while (true)
                {
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("==================================================");
                    Console.WriteLine("    📚 LIBRARY MANAGEMENT SYSTEM - V5.0 FINAL     ");
                    Console.WriteLine("==================================================");
                    Console.ResetColor();

                    Console.WriteLine("1.  📖 Books & Authors (Add, Sort, Categories)");
                    Console.WriteLine("2.  👥 Members Management (Add, Search)");
                    Console.WriteLine("3.  🔄 Transactions (Borrow & Return Book)");
                    Console.WriteLine("4.  📊 Statistics & Reports (Top Books/Members)");
                    Console.WriteLine("5.  🔍 Advanced Filters (Date Range Search)");
                    Console.WriteLine("0.  🚪 Exit Program");

                    Console.Write("\nSelect an Option: ");
                    var choice = Console.ReadLine();

                    if (choice == "0") break;

                    Console.Clear();
                    switch (choice)
                    {
                        case "1":
                            Console.WriteLine("--- Books & Authors Management ---");
                            Console.WriteLine("1. Add Multiple Books (Enter Total Copies)");
                            Console.WriteLine("2. Show All Books (Sorted)");
                            Console.WriteLine("3. Browse Books by Category");
                            var c1 = Console.ReadLine();
                            if (c1 == "1")
                            {
                                var books = GetBooksFromUser( context );
                                context.Books.AddRange(books);
                                SafeSaveChanges(context, "All books added successfully!");
                            }
                            else if (c1 == "2") ShowBooks_sort(context);
                            else if (c1 == "3") BrowseBooksByCategory(context);
                            break;

                        case "2":
                            Console.WriteLine("--- Members Management ---");
                            Console.WriteLine("1. Add New Member");
                            Console.WriteLine("2. Search for Member (Email/Phone)");
                            var c2 = Console.ReadLine();
                            if (c2 == "1") AddNewMember(context);
                            else if (c2 == "2") search_member(context);
                            break;

                        case "3":
                            Console.WriteLine("--- Transactions ---");
                            Console.WriteLine("1. Borrow a Book (Withdraw Copy)");
                            Console.WriteLine("2. Return a Book (Return Copy + Check Fees)");
                            Console.WriteLine("3. View Full Borrowing History");
                            var c3 = Console.ReadLine();
                            if (c3 == "1") BorrowBook(context);
                            else if (c3 == "2") ReturnBook(context);
                            else if (c3 == "3") ViewAllTransactions(context);
                            break;

                        case "4":
                            Console.WriteLine("--- Library Statistics & Power Insights ---");
                            Console.WriteLine("1. General Statistics (Total Counts)");
                            Console.WriteLine("2. Top 5 Most Borrowed Books");
                            Console.WriteLine("3. Most Active Members");
                            Console.WriteLine("4. Monthly Borrowing Trends");
                            Console.WriteLine("5. Books That Never Left the Library");
                            var c4 = Console.ReadLine();
                            if (c4 == "1") statistics(context);
                            else if (c4 == "2") Show_Top_borrowingbooks(context);
                            else if (c4 == "3") Show_Top_Members(context);
                            else if (c4 == "4") Borrowing_Trends(context);
                            else if (c4 == "5") BooksNeverBorrow(context);
                            break;

                        case "5":
                            Console.WriteLine("--- Advanced Search ---");
                            RangeDate(context);
                            break;

                        default:
                            Console.WriteLine("Invalid Selection. Try again.");
                            break;
                    }

                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine("\n--------------------------------------------------");
                    Console.WriteLine("Operation Finished. Press any key to go back...");
                    Console.ResetColor();
                    Console.ReadKey();
                }
            }

            Console.WriteLine("Goodbye! Thanks for using our Library System.");
        }

        #region old_ADD
        //static void AddNEWBOOK(AppDBContext context)

        //    {
        //        Console.Write("Enter Title: ");
        //        var title = Console.ReadLine();
        //        Console.Write("Enter Author: ");
        //        var author = Console.ReadLine();
        //        Console.Write("Enter ISBN: ");
        //        string isbn = Console.ReadLine();
        //        Console.WriteLine("enter totals copies");
        //        int.TryParse(Console.ReadLine(), out int total_copies);
        //        Console.Write("Enter Publication Year: ");


        //        if (int.TryParse(Console.ReadLine(), out int year))
        //        {
        //            var book = new Book
        //            {
        //                Title = title,
        //                //AuthorId = author,
        //                ISBN = isbn,
        //                PublicationYear = year,
        //                TotalCopies = total_copies,
        //            };
        //            book.AvailableCopies = total_copies;
        //            context.Books.Add(book);  
        //            SafeSaveChanges(context, " added book successfully");  

        //        }

        //    } 
        #endregion

      
        public static List<Book> GetBooksFromUser(AppDBContext context)
        {
            var booksList = new List<Book>();

            Console.WriteLine("\n--- Available Categories ---");
            var categories = context.Categories.ToList();
            foreach (var c in categories) Console.WriteLine($"[{c.Id}] {c.Name}");
            Console.WriteLine("----------------------------");

            Console.Write("How many books to add? ");
            if (!int.TryParse(Console.ReadLine(), out int count)) return booksList;

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"\n--- Entering Book #{i + 1} ---");
                var book = new Book();

                Console.Write("Title: "); book.Title = Console.ReadLine();
                Console.Write("Author ID: "); book.AuthorId = int.Parse(Console.ReadLine());
                Console.Write("ISBN: "); book.ISBN = Console.ReadLine(); // أضفت الـ ISBN عشان ميعملش Error
                Console.Write("Total Copies: "); book.TotalCopies = int.Parse(Console.ReadLine());
                book.AvailableCopies = book.TotalCopies;

                Console.Write("Enter Category ID for this book: ");
                if (int.TryParse(Console.ReadLine(), out int catId))
                {
                    book.BookCategories.Add(new BookCategory { CategoryId = catId });
                }

                // الكود السحري الناقص هنا:
                // لازم نبلغ الـ context إن الكتاب ده بقى "تحت إشرافه"
                context.Books.Add(book);
                booksList.Add(book);
            }

            // دلوقتي لما تعمل SaveChanges، الداتابيز هتحس بكل الكتب الجديدة
           

            Console.WriteLine("\n✅ Done! Books and their Categories are saved.");
            return booksList;
        }
        static void AddNewMember(AppDBContext context)
            {
                Console.Write("Enter First Name: ");
                string fname = Console.ReadLine();
                Console.Write("Enter Last Name: ");
                string lname = Console.ReadLine();
                Console.Write("Enter Email: ");
                string email = Console.ReadLine();
                Console.WriteLine("Enter Phone num");
               string phone_number = Console.ReadLine();

            var member = new Member
                {
                    FirstName = fname,
                    LastName = lname,
                    Email = email,
                    MembershipDate = DateTime.Now,
                    PhoneNumber=phone_number
                };

                context.Members.Add(member);
                SafeSaveChanges(context,"add member sucsessfully");
                Console.WriteLine("\nMember added successfully! Press any key...");
                Console.ReadKey();
            }

            static void search_member (AppDBContext context)
            {
                Console.WriteLine("Search by: \n 1- Phone Number \n 2- Email");
                var input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        Console.Write("Enter Phone Number: ");
                        var phone = Console.ReadLine();
                        var memberByPhone = context.Members.FirstOrDefault(x => x.PhoneNumber == phone);

                        if (memberByPhone != null)
                        {
                            DisplayMemberResult(memberByPhone);
                        }
                        else
                            Console.WriteLine("not found");

                        break;

                    case "2":
                        Console.Write("Enter Email: ");
                        var email = Console.ReadLine();
                        var memberByEmail = context.Members.FirstOrDefault(x => x.Email == email);
                        if (memberByEmail != null)
                        {
                            DisplayMemberResult(memberByEmail);


                        }  else Console.WriteLine("not found");

                            // عرض النتيجة
                            DisplayMemberResult(memberByEmail);
                        break;

                    default:
                        Console.WriteLine(" Invalid operation.");
                        break;
                }

            } 

            static void DisplayMemberResult( Member member )
            {
                if (member != null)
                {
                    Console.WriteLine($" full name: {member.FirstName} {member.LastName} ID: {member.Id}");
                }
                else
                {
                    Console.WriteLine("not found ");
                    return;
                }
                Console.ReadKey ();
            }

            static bool Memberborrowable(AppDBContext context, int member_id)
            {
                int count_borrow = context.BorrowingTransactions.Count(x => x.MemberId == member_id && x.DateReturn == null);
                int limit = 3;
                return count_borrow < limit;
            }


            static void BorrowBook(AppDBContext context)
            {
                Console.WriteLine("enter id member ");
                if (!int.TryParse(Console.ReadLine(), out int memberid))
                {
                    return;
                }
                
                var member_is_found= context.Members.FirstOrDefault(x=>x.Id==memberid);
                if (member_is_found == null)
                {
                    Console.WriteLine("member not here ");
                    return;
                }
                Console.WriteLine("enter id book ");
                if (!int.TryParse(Console.ReadLine(), out int bookid))
                {
                    return;
                }


                var book_is_it_found = context.Books.FirstOrDefault(x => x.Id == bookid);
                if (book_is_it_found == null)
                {
                    Console.WriteLine(" book not here ");
                    return;
                }


                var book_borrow = context.BorrowingTransactions.Any(x => x.BookId == bookid && x.DateReturn == null);
                if (book_borrow)
                {
                    Console.WriteLine(" I can't ");
                    return;
                }
                if (! Memberborrowable(context,memberid) )
                {
                    Console.WriteLine("you reached the maximum");
                    return;
                }


                var trans = new BorrowingTransaction
                                {
                                    BookId = bookid,
                                    MemberId = memberid,
                                    Dateborrow = DateTime.Now
                                };

                context.BorrowingTransactions.Add(trans);
                book_is_it_found.AvailableCopies--;
                SafeSaveChanges(context, "trans of borrow done ");
                 
            }


        static void ReturnBook(AppDBContext context)
        {
            Console.WriteLine("enter book id ");
            if (!int.TryParse(Console.ReadLine(), out int b_id)) return;

            var return_book = context.BorrowingTransactions.Include(x => x.Book)
                                     .FirstOrDefault(x => x.BookId == b_id && x.DateReturn == null);

            if (return_book != null)
            {
                return_book.DateReturn = DateTime.Now;
                var total_days = (return_book.DateReturn.Value - return_book.Dateborrow).TotalDays;

                if (total_days > 14)
                {
                    int extra_fees = (int)Math.Ceiling(total_days - 14);
                    int fees = extra_fees * 10;
                    Console.WriteLine($"your late {extra_fees} days and you must pay {fees} pounds ");
                }

                if (return_book.Book != null)
                {
                    return_book.Book.AvailableCopies++;

                    // --- التعديل الجديد هنا (دمج نظام الحجز) ---
                    // بندور على أول واحد في طابور الحجز للكتاب ده
                    var nextInLine = context.Reservations
                        .Where(r => r.BookId == b_id && r.IsActive)
                        .OrderBy(r => r.ReservationDate)
                        .FirstOrDefault();

                    if (nextInLine != null)
                    {
                        Console.WriteLine("\n***************************************************");
                        Console.WriteLine($"NOTIFICATION: Book '{return_book.Book.Title}' is now available!");
                        Console.WriteLine($"The next person in line is: {nextInLine.MemberName}");
                        Console.WriteLine("***************************************************\n");

                        // بنقفل الحجز لأنه خلاص أخد التنبيه (أو نخليه Active لحد ما يستلم فعلياً)
                        nextInLine.IsActive = false;
                    }
                }

                SafeSaveChanges(context, "return is done");
            }
            else
            {
                Console.WriteLine(" book is already here ");
            }
        }

        static void ViewAllTransactions(AppDBContext context)
            {
                // Using .Include() for Eager Loading (Referential Integrity in action)
                var logs = context.BorrowingTransactions
                    .Include(t => t.Member)
                    .Include(t => t.Book)
                    .ToList();

                Console.WriteLine("\n--- Borrowing History ---");
                foreach (var log in logs)
                {
                    string status = log.DateReturn.HasValue
                        ? $"Returned on {log.DateReturn.Value.ToShortDateString()}"
                        : "STILL BORROWED";

                    Console.WriteLine($"ID: {log.Id} | Member: {log.Member.FirstName} | Book: {log.Book.Title} | Status: {status}");
                }
                Console.WriteLine("\nPress any key to return to menu...");
                Console.ReadKey();
            }

            static void statistics (AppDBContext context)
            {
                Console.WriteLine("\n--- Library Statistics ---");
                var total_members= context.Members.Count();
                var total_books= context.Books.Count();
                var total_books_is_already_borrowing = context.BorrowingTransactions.Count(x=>x.DateReturn==null);
            var Average_borrowing = context.BorrowingTransactions
                                      .Where(x => x.DateReturn.HasValue) // الخطوة دي بتتم في الداتابيز (SQL)
                                     .AsEnumerable()                   // الخطوات اللي جاية بتتم في الـ RAM (C#)
                                     .Select(x => (x.DateReturn.Value - x.Dateborrow).TotalDays)
                                     .DefaultIfEmpty(0)                // لو مفيش بيانات، ارجع 0 بدل ما تضرب Exception
                                     .Average();
            Console.WriteLine($"Average trend:{Average_borrowing:F1} days");
             
            Console.WriteLine($" members: {total_members}");
                Console.WriteLine($"books:{total_books}");
                Console.WriteLine($"books currently on loan : {total_books_is_already_borrowing}");
                Console.ReadKey();

            }

            static void Show_Top_borrowingbooks(AppDBContext context)
            {
                var top_books = context.BorrowingTransactions
                    .GroupBy(t => t.Book.Title)
                    .Select(group => new
                    {
                       Title= group.Key,
                       count = group.Count()

                    })
                    .OrderByDescending(x=>x.count)
                    .Take(5)
                    .ToList();
                if ( top_books.Any())
                {
                    foreach (var topItem in top_books)
                    {
                        Console.WriteLine($"the title : {topItem.Title} and the count of borrowing : {topItem.count}");
                    }

                } else
                {
                    Console.WriteLine("there is no books");
                }

            }


            static void BooksNeverBorrow (AppDBContext context)
            {
                var NeverBorrow = context.Books
                    .Where(b => !context.BorrowingTransactions.Any(t => t.BookId == b.Id))
                    .Include(b=>b.Author)
                   .Select(b => new { b.Title, b.Author })
                   .ToList();
                if (NeverBorrow.Any())
                { 
                foreach (var itemNever in NeverBorrow)
                {
                    Console.WriteLine($"title is {itemNever.Title}, Auther is {itemNever.Author.Name} ");
                }
                }
                else Console.WriteLine("All books in the library have been borrowed at least once! ");
                
            }




            static void Show_Top_Members(AppDBContext context)
            {
                var topMembers = context.BorrowingTransactions
                    .GroupBy(t => new { t.Member.FirstName, t.Member.LastName })
                    .Select(group => new
                    {
                        First_name=group.Key.FirstName,
                        LastName=group.Key.LastName,
                        Count = group.Count()


                    })
                    .OrderByDescending(x => x.Count)
                    .Take(5)
                    .ToList();
                if (topMembers.Any())
                {
                    foreach (var topMember in topMembers)
                    {
                        Console.WriteLine($"the Full name  : {topMember.First_name}  {topMember.LastName}and the count of borrowing : {topMember.Count}");
                    }

                }
                else
                {
                    Console.WriteLine("there is no top members ");
                }

            }
            static void RangeDate(AppDBContext context) 
            {
                Console.WriteLine("\n--- Filter Transactions by Date ---");

                // 1. استقبال التواريخ من المستخدم بأمان
                Console.Write("Enter Start Date (yyyy-mm-dd): ");
                if (!DateTime.TryParse(Console.ReadLine(), out DateTime startDate))
                {
                    Console.WriteLine("Invalid Start Date format.");
                    return;
                }

                Console.Write("Enter End Date (yyyy-mm-dd): ");
                if (!DateTime.TryParse(Console.ReadLine(), out DateTime endDate))
                {
                    Console.WriteLine("Invalid End Date format.");
                    return;
                }
                var Date_range= context.BorrowingTransactions.Where(b=>b.Dateborrow>=startDate && b.DateReturn<=endDate)
                    .Select(t => new
                    {
                        BookTitle = t.Book.Title,
                        MemberName = t.Member.FirstName + " " + t.Member.LastName,
                        BorrowDate = t.Dateborrow
                    })
                     .ToList();
                Console.WriteLine($"Results from{startDate.ToShortDateString} to {endDate.ToShortDateString} ");
                if (Date_range.Any())
                {
                    foreach (var date in Date_range)
                    {
                        Console.WriteLine($"- {date.BorrowDate.ToShortDateString()}: '{date.BookTitle}' by {date.MemberName}");
                    }
                }
                else
                {
                    Console.WriteLine("No transactions found in this period.");
                }
            }





            static void ShowBooks_sort (AppDBContext context)
            {

                Console.WriteLine( "1-sort title A-Z");
                Console.WriteLine("2-sort title Z-A ");
                Console.WriteLine("3-Sort year of Publication");
                var  input = Console.ReadLine();
                var booksQuery = context.Books
                .Include(b => b.Author)
                .AsQueryable();
                booksQuery = input switch
                {
                    "1" => booksQuery.OrderBy(b => b.Title),
                    "2" => booksQuery.OrderByDescending(b => b.Title),
                    "3" => booksQuery.OrderBy(b => b.PublicationYear),
                    _ => booksQuery.OrderBy(b => b.Id)


                };

                var results_sort = booksQuery.ToList();
                foreach (var item in results_sort)
                {
                    Console.WriteLine($"ID: {item.Id} | Title: {item.Title} | Author:{item.Author.Name}");
                }



            }

            static void Borrowing_Trends(AppDBContext context)
            {
                var trends = context.BorrowingTransactions
                                    .GroupBy(t => t.Dateborrow.Month)
                                    .Select(g => new { Month = g.Key, Count = g.Count() })
                                    .OrderBy(g => g.Month)
                                    .ToList();

                Console.WriteLine("\n--- Monthly Borrowing Trends ---");
                foreach (var item in trends)
                {
                    Console.WriteLine($"Month {item.Month}: {item.Count} borrowings");
                }
            }


            static void BrowseBooksByCategory(AppDBContext context)
            {
                Console.WriteLine("\n--- Browse Books by Category ---");

                // عرض التصنيفات للمستخدم ليختار منها
                var categories = context.Categories.ToList();
                foreach (var c in categories) Console.WriteLine($"{c.Id}. {c.Name}");

                Console.Write("Enter Category ID: ");
                int catId = int.Parse(Console.ReadLine());

                // السحر هنا: بنجيب الكتاب + المؤلف + الجدول الوسيط + اسم التصنيف
                var books = context.Books
                    .Include(b => b.Author) // هات بيانات المؤلف
                    .Include(b => b.BookCategories) // ادخل للجدول الوسيط
                        .ThenInclude(bc => bc.Category) // ومنه هات اسم التصنيف
                    .Where(b => b.BookCategories.Any(bc => bc.CategoryId == catId))
                    .AsNoTracking() // ليفيل 5: بنستخدمها للقراءة فقط عشان نسرع الأداء
                    .ToList();

                foreach (var b in books)
                {
                    Console.WriteLine($"- {b.Title} (Author: {b.Author.Name})");
                }
            }


            static void SafeSaveChanges(AppDBContext context, string successMessage)
                        {
                try
                                    {
                    context.SaveChanges();
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"✅ Success: {successMessage}");
                    Console.ResetColor();
                                     }
                catch (Exception ex)
                                       {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("❌ Database Error: Action failed. Please try again.");
                    // Console.WriteLine(ex.Message); // فك الكومنت لو عايز تشوف الخطأ بالتفصيل وأنت بتجرب
                    Console.ResetColor();
                                        }
                                 }


        





        }


        }
        
    

