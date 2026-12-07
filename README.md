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
- Entity Framework Core CLI 9 (`dotnet tool install --global dotnet-ef --version 9.0.0`)
- An IDE such as [Visual Studio](https://visualstudio.microsoft.com/) or [Visual Studio Code](https://code.visualstudio.com/)

### Installation

1. Clone the repository:

   ```bash
   git clone https://github.com/ilDevBruno/LibraryMS
   ```

2. Navigate to the project directory:

   ```bash
   cd LibraryMS
   ```

3. In development, configure your MySQL connection string in `.env`:

   ```dotenv
   ConnectionStrings__DefaultConnection=Server=localhost;Port=3306;Database=libraryms;User=root;Password=your-password
   ```

   The `.env` file is loaded only in the Development environment. In other environments, provide
   `ConnectionStrings__DefaultConnection` through the process environment or deployment secret store.

4. Apply Entity Framework migrations:

   ```bash
   dotnet ef database update
   ```

5. Run the application:

   ```bash
   dotnet run
   ```

6. In Development, open Swagger UI at:

   ```text
   http://localhost:5014/swagger
   ```

   The generated Swagger document is available at:

   ```text
   http://localhost:5014/swagger/v1/swagger.json
   ```

## Testing

Tests live in the root `Tests` directory in their own project:

```bash
dotnet test
```

## 📄 License

This project is open-source and available under the [MIT License](LICENSE).
