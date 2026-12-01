# 📚 Library Management System

A simple Library Management System built with **ASP.NET Core**. The project aims to provide a straightforward way to manage books, authors, and library operations while exploring modern .NET development practices.

## 🚀 Features

- **Book Management** – Create, view, update, and delete books.
- **Author Management** – Manage book authors.
- **Book Search** – Search and filter books.
- **Loan Management** – Register book loans and returns.
- **Availability Tracking** – Keep track of available and borrowed books.

## 🛠️ Technologies

- **C#**
- **ASP.NET Core**
- **Entity Framework Core**
- **MySQL**
- **RESTful API**
- **Swagger / OpenAPI**

## ⚙️ Getting Started

### Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download)
- [MySQL Server](https://dev.mysql.com/downloads/mysql/)
- An IDE such as [Visual Studio](https://visualstudio.microsoft.com/) or [Visual Studio Code](https://code.visualstudio.com/)

### Installation

1. Clone the repository:

   ```bash
   git clone https://github.com/your-username/LibraryMS.git
   ```

2. Navigate to the project directory:

   ```bash
   cd LibraryMS
   ```

3. Configure your MySQL connection string in `.env`.

4. Apply Entity Framework migrations:

   ```bash
   dotnet ef database update
   ```

5. Run the application:

   ```bash
   dotnet run
   ```

6. Access the API through Swagger (if enabled):

   ```text
   https://localhost:<port>/swagger
   ```

## 📄 License

This project is open-source and available under the [MIT License](LICENSE).
