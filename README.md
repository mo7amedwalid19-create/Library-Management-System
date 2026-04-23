# 📚 Library Management System

A robust and scalable Library Management System built with **C#** and **Entity Framework Core**. This project demonstrates the implementation of core software engineering principles, including OOP, database relationships, and advanced LINQ querying.

---

## 🚀 Tech Stack

* **Language:** C# (.NET 8.0)
* **Data Access:** Entity Framework Core
* **Database:** Microsoft SQL Server (MS SQL)
* **Architecture:** Console Application with Repository-style logic.

---

## ✨ Key Features

* **Book Management:** Full CRUD operations for books, including tracking available copies.
* **Advanced Category System:** Supports **Many-to-Many** relationships between Books and Categories using a join table.
* **Borrowing Transactions:** Tracks member borrowings, returns, and calculates duration.
* **Data Filtering & Sorting:** Dynamic sorting of books (Title A-Z, Year, etc.) and category-based browsing.
* **Smart Statistics:**
    * Calculates the average borrowing duration using optimized LINQ queries.
    * Identifies top authors and most borrowed categories.
* **Input Validation:** Robust error handling using `TryParse` and custom validation logic to prevent runtime crashes.

---

## 🛠️ How to Run

1.  **Clone the repository:**
    ```bash
    git clone [https://github.com/YourUsername/Library-Management-System.git](https://github.com/YourUsername/Library-Management-System.git)
    ```
2.  **Database Setup:**
    * Update the `ConnectionString` in your `AppDBContext` class.
    * Run the following command in the **Package Manager Console** to create the database:
    ```powershell
    Update-Database
    ```
3.  **Build and Run:** Press `F5` in Visual Studio.

---

## 📊 Database Schema Highlights

The system is built on a relational database model that ensures data integrity:
* **One-to-Many:** Authors to Books.
* **Many-to-Many:** Books to Categories (via `BookCategory` join table).
* **One-to-Many:** Members to Borrowing Transactions.

---

## 💡 Technical Highlights

* **IQueryable vs IEnumerable:** Implemented optimized data fetching to ensure memory efficiency.
* **SQL Translation:** Handled complex LINQ-to-SQL translation challenges using `AsEnumerable()` for client-side evaluation where necessary.
* **Eager Loading:** Used `.Include()` and `.ThenInclude()` to prevent "NullReferenceExceptions" and optimize database round-trips.

---

## 👨‍💻 Author

**Mohamed Walid**
* Student at the Faculty of Artificial Intelligence, Menoufia University.
* Junior Full Stack .NET Developer.
 
