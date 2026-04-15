# Education Centre Management System

A comprehensive console-based application for managing education centre operations, including student, teacher, and administrator management with normalized subject assignment using object-oriented design principles.

## Overview

This system demonstrates a professional multi-layered architecture for managing users and their associated subjects in an educational institution. Built in C# with SQL Server as the database backend, it showcases best practices in OOP, data normalization, and layered application design.

## Technology Stack

- **Language:** C# (.NET 10.0)
- **Database:** SQL Server 2022 (EducationCentreDB)
- **Architecture:** Layered (Models, DataAccess, Business, UserInterface)
- **Key Dependencies:**
  - Microsoft.Data.SqlClient (5.1.5)
  - Microsoft.Extensions.Configuration (8.0.0)

## Project Structure

```
ApplicationDevelopmentConsoleCW/
├── Models/                    # Data models
│   ├── Person.cs             # Base person class
│   ├── Student.cs            # Student model inheriting from Person
│   ├── Teacher.cs            # Teacher model inheriting from Person
│   ├── Admin.cs              # Administrator model inheriting from Person
│   ├── Subject.cs            # Subject model
│   └── UserSubject.cs        # Junction table for many-to-many relationships
├── DataAccess/               # Database access layer
│   ├── DatabaseHelper.cs     # Connection and utility methods
│   ├── PersonDataAccess.cs   # Person CRUD operations
│   ├── StudentDataAccess.cs  # Student-specific operations
│   ├── TeacherDataAccess.cs  # Teacher-specific operations
│   ├── AdminDataAccess.cs    # Admin-specific operations
│   ├── SubjectDataAccess.cs  # Subject CRUD operations
│   └── UserSubjectDataAccess.cs  # Subject enrollment operations
├── Business/                 # Business logic layer
│   ├── PersonManager.cs      # Person management logic
│   ├── SubjectManager.cs     # Subject management logic
│   ├── UserSubjectManager.cs # Subject assignment logic
│   └── ValidationHelper.cs   # Input validation utilities
├── UserInterface/            # Presentation layer
│   ├── MenuSystem.cs         # Main menu orchestration
│   ├── InputHelper.cs        # User input handling
│   └── UIDisplay.cs          # Console display utilities
├── Program.cs               # Application entry point
├── appsettings.json         # Configuration (includes connection string)
└── ApplicationDevelopmentConsoleCW.csproj  # Project file
```

## Architecture

### Layered Architecture
1. **Models Layer** - Defined data structures with inheritance hierarchy (Person → Teacher/Student/Admin)
2. **DataAccess Layer** - Direct database communication and SQL operations
3. **Business Layer** - Business logic, validation, and orchestration
4. **UserInterface Layer** - Console menu system and user interactions

### Key Design Patterns
- **Inheritance:** Person base class with Teacher, Student, and Admin subclasses
- **Normalization:** Many-to-many relationships between Users and Subjects via UserSubject junction table
- **Separation of Concerns:** Clear separation between data access, business logic, and UI
- **Dependency Injection:** Business managers injected into MenuSystem

## Setup & Installation

### Prerequisites
- .NET 10.0 SDK or later
- SQL Server 2022 (or compatible SQL Server instance)
- Windows environment

### Database Setup

1. Ensure SQL Server is running and accessible via `localhost\SQLEXPRESS`
2. Create a database named `EducationCentreDB` in SQL Server
3. Run the database initialization script (create tables for Person, Student, Teacher, Admin, Subject, UserSubject)

### Running the Application

1. Update the connection string in `appsettings.json` if needed:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Data Source=localhost\\SQLEXPRESS;Initial Catalog=EducationCentreDB;Integrated Security=True;..."
   }
   ```

2. Build the solution:
   ```powershell
   dotnet build
   ```

3. Run the application:
   ```powershell
   dotnet run
   ```

The application will verify database connectivity and launch the main menu system.

## Features

- **User Management**
  - Add, view, update, and delete Students, Teachers, and Administrators
  - Manage contact information (Name, Email, Telephone)
  - Role-based user classification

- **Subject Management**
  - Create and manage subjects
  - View all available subjects

- **Subject Assignment**
  - Assign subjects to students (no limits - normalized design)
  - Manage teacher-subject associations
  - Update and remove assignments

- **Input Validation**
  - Name validation (letters and spaces only)
  - Email validation (proper format)
  - Telephone validation (numeric format)
  - User-friendly error messages

- **Database Integration**
  - Connection verification on startup
  - Error handling and logging
  - Persistent data storage

## Usage

Upon running the application, you'll be presented with a menu system. Navigate using the provided options to:
- Manage students, teachers, and administrators
- Create and view subjects
- Assign subjects to users
- Update user information
- Delete records

The application validates all inputs and provides clear feedback for successful or failed operations.

## Error Handling

The application includes comprehensive error handling:
- Database connection verification at startup
- Input validation with specific error messages
- Exception handling with user-friendly displays
- Graceful error recovery with detailed logging

## Future Enhancements

- GUI implementation (WinForms/WPF)
- Advanced reporting features
- Attendance tracking
- Grades management
- Authentication/Authorization system
- Data export capabilities
- Performance analytics

## License

This project is part of an academic education Centre management system assignment.

## Author

Created as a demonstration of professional C# development practices with layered architecture and object-oriented design principles.

---

**Last Updated:** 2025
