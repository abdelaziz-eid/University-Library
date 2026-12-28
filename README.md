School Library Management System

A simple web application that helps a school librarian manage books, students, loans, and returns.

 Features

- Librarian login
- Add, edit, and delete books and students
- Lend books to students and record returns
- View library statistics and overdue loans
- Arabic interface that works on phones and computers

 Technologies Used

- **C# and ASP.NET Core MVC (.NET 8)** for the web application
- **Entity Framework Core** for database access
- **SQL Server** for data storage
- **Razor, HTML, CSS, and JavaScript** for the user interface
- **Session** for keeping users signed in

 How to Run

1. Install .NET 8 and SQL Server.
2. Open `projectiti/Models/Context.cs` and update the connection string in `OnConfiguring` to match your SQL Server. The default database name is `project_iti`.
3. Open a terminal in the folder containing `projectiti.csproj`.
4. Run these commands.

powershell
dotnet restore
dotnet ef database update
dotnet run


If `dotnet ef` is unavailable, install it with `dotnet tool install --global dotnet-ef --version 8.0.8`.

5. Open the URL shown in the terminal.
6. Sign in with a librarian account from the `Admins` table. The project does not create a default account automatically.

 Project Structure

- `Controllers` handles application requests and actions.
- `Models` contains data models and the database connection.
- `Views` contains the interface pages.
- `wwwroot` contains CSS, JavaScript, and images.
- `Migrations` contains database schema changes.
