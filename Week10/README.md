# Week 10 - Lesson Practice

## Concepts
Chapter 16: ADO.NET, data providers, SqlConnection, SqlCommand, SqlDataAdapter, DataSet and a contact form that inserts, updates, deletes and displays records.

## Chapter summary
- ADO.NET is a set of classes that connects an application to a database to retrieve, change and update data. It works in connected or disconnected mode.
- Its two main components are the data providers and the DataSet. The four core provider classes are Connection, Command, DataReader and DataAdapter.
- Each provider has its own namespace. System.Data holds common classes such as DataSet and DataTable; System.Data.SqlClient holds the SQL Server classes.
- A connection string names the server (Data Source), the database (Initial Catalog) and the login: Integrated Security for Windows, or User ID and Password.
- SqlCommand runs SQL. ExecuteNonQuery is for INSERT, UPDATE and DELETE and returns the number of affected rows. ExecuteScalar returns one value. ExecuteReader returns a SqlDataReader.
- SqlDataReader is connected, fast, read-only and forward-only. DataSet is a disconnected copy in memory that can hold several tables.
- SqlDataAdapter is the bridge between them: Fill loads the DataSet and Update sends changes back.
- SqlCommandBuilder generates the other SQL statements from a SELECT on a single table that has a primary key.
- Parameters such as @id keep user input separate from the SQL text and help prevent SQL injection.


## Examples from the lesson
The comments in [Form1.cs](practice/Form1.cs) identify the source chapter and slide for each example. Some short examples follow the supplied Gaddis Visual C# fourth edition slides directly; others adapt them with input controls, event handlers or error handling. Added practice code is marked. Slide numbers refer to positions in your supplied PowerPoint, whose section numbers sometimes differ from the chapter number.

## Visual Studio files
- Form1.cs contains the constructor and button Click handlers, in the style used in class.
- Form1.Designer.cs contains control creation and InitializeComponent.
- Program.cs starts the application.

Open practice/Week10.csproj in Visual Studio on Windows with the .NET desktop development workload and .NET Framework 4.8 targeting pack. Press F5. Use View Designer on Form1.cs to see the form; edit exercise logic in Form1.cs.

## Database setup
This form needs SQL Server. Run this script from slide 17 in SQL Server Management Studio:

```sql
CREATE DATABASE ContactDB
GO
USE ContactDB
GO
CREATE TABLE contact(
[ID]     INT PRIMARY KEY,
[NAME]   VARCHAR(100),
[MOBILE] VARCHAR(100))
```

The connection string uses `(local)` with your Windows login. For SQL Server Express, change Data Source in Form1.cs to `.\SQLEXPRESS` (written with two backslashes inside a normal C# string).

## Practice checks
Create the database first, then run the form. Insert ID 1 with a name and mobile: Saved... and the row appears. Change the name and choose Update: Updated... Choose Delete: Deleted... and the row disappears. Updating or deleting an ID that does not exist displays a message, as does inserting the same ID twice or typing text for ID. Without SQL Server the form still opens, and the buttons display a database error. The slides load data in the form's Load event and test `result < 0`; this practice uses a Load contacts button and tests `result == 0`, because these commands return 0 when no row matches.

## Code images
These are generated illustrations of the included Form1.cs lesson examples, not personal Visual Studio screenshots. Repository preparation and supporting code used AI assistance.

![Lesson example 1](screenshot/code-01.png)

![Lesson example 2](screenshot/code-02.png)

Source: supplied Chapter 16 PowerPoint, Gaddis, Starting Out with Visual C#, fourth edition. The original slides are not redistributed here.