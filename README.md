# ITELEC2 Week 1 Activity



Name: Efren V. Taguibulosan

Section: 3.5



## Programs

- Program1\_Hello: prints a greeting and my details.

- Program2\_Profile: stores a student profile in variables and prints it.

- Program3\_BillSplitter: shows integer division, remainder, and exact division.



## What I learned

- Compile errors I triggered:

- CS1002 (a semicolon is missing at the end of a statement).

- CS0103 (the name does not exist in the current context, because C# is case-sensitive, so `console` is not the same as `Console`).

- My prediction for 250 / 4 with int values was 62.5 and the result was 62, because integer division drops the decimal part. Using % gave the leftover of 2, and casting to double gave the exact 62.50.

## Week 5: Canteen Orders (Midterm Milestone)

A Windows Forms app that adds, views, updates, and deletes canteen orders in a SQL Server LocalDB database. All data is fictional.

### Prerequisites
- Windows with Visual Studio (.NET desktop development workload)
- .NET SDK
- SQL Server LocalDB (installed with the Visual Studio "Data storage and processing" workload)

### Database setup
1. In Visual Studio, open View > SQL Server Object Explorer.
2. Open a new query on (localdb)\MSSQLLocalDB.
3. Run Week4_CRUD\setup.sql. It creates the database CanteenTestDb and the Orders table.

### How to run
1. Open Week5_Midterm\Week5_Midterm.csproj in Visual Studio.
2. Press F5.

### Project structure
- Week5_Midterm: the integrated Windows Forms app
  - Form1.cs: input validation and status messages
  - OrderRepository.cs: all database code, using parameterized queries
- Week4_CRUD: console CRUD version and setup.sql
- Week3_Prototype: GUI prototype
- Week2_Prototype: Order class and encapsulation
- Week1 programs: Program1_Hello, Program2_Profile, Program3_BillSplitter

### Notes
- The database uses Windows authentication, so there are no passwords in the code.



