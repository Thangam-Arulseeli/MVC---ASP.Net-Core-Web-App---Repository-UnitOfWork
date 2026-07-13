using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Department> Departments { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        // The Fluent API in OnModelCreating is mainly used when you need more control or when conventions are not enough.
        // This is not Required,  if your classes follow EF Core conventions (If it is set in the Model). So no Fluent API is required.
        // In enterprise projects, OnModelCreating() is often used for these configurations rather than Data Annotations
        // because it provides greater flexibility and keeps entity classes clean.
        {
            base.OnModelCreating(modelBuilder); 
            // Its purpose is to explicitly tell EF Core how your classes should map to database tables
            // and how relationships, keys, constraints, indexes, etc., should be configured.

            modelBuilder.Entity<Department>()
                .HasMany(d => d.Students)
                .WithOne(s => s.Department)
                .HasForeignKey(s => s.DepartmentId);
        }
    }
}

/*
 * Foreign Key Delete Behavior Options in EF Core:
 * 
 If a Department is deleted:
----------------------------
Cascade → Students are automatically deleted                            .OnDelete(DeleteBehavior.Cascade); // This is the default behavior in EF Core for required relationships; Automatically delete all Students when Departemnt is deleted
Restrict → Cannot delete the Department while Students exist            .OnDelete(DeleteBehavior.Restrict); // Cannot delete Department when Students exist (FK must be nullable)
SetNull → Student.DepartmentId becomes NULL (FK must be nullable)       .OnDelete(DeleteBehavior.SetNull); // Student Model : public int? DepartmentId { get; set; } ;; Student.DepartmentId = NULL when Department is deleted
NoAction → Database enforces the constraint                             .OnDelete(DeleteBehavior.NoAction); // (Database decides whether deletion is allowed.) ; Database will throw an error if you try to delete a Department that has Students; The database will enforce the constraint, and you must handle it in your application logic.
 */

/*
 * 2. Configure Indexes
 protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<Student>()
        .HasIndex(s => s.Email);
}
SQL Generated
----------------
CREATE INDEX IX_Students_Email
ON Students(Email)
---------------------------------------

Unique Index  (Now duplicate emails are not allowed)
-------------
modelBuilder.Entity<Student>()
    .HasIndex(s => s.Email)
    .IsUnique();
------------------------------------

Composite Index  (Now duplicate combinations of FirstName and LastName are not allowed) -- (Creates an index on both columns.)
-----------------
modelBuilder.Entity<Student>()
    .HasIndex(s => new
    {
        s.FirstName,
        s.LastName
    });
-----------------------------------------

Required Propert  (Name NVARCHAR(MAX) NOT NULL)
-----------------
modelBuilder.Entity<Student>()
    .Property(s => s.Name)
    .IsRequired();
-----------------------------------

Maximum Length  (NVARCHAR(50))
---------------
modelBuilder.Entity<Student>()
    .Property(s => s.Name)
    .HasMaxLength(50);
----------------------------------

Default Value    --- 1. If no value is provided, IsActive = true
-------------
modelBuilder.Entity<Student>()
    .Property(s => s.IsActive)
    .HasDefaultValue(true);


Default SQL Value  --- 2. If no value is provided, CreatedDate = current SQL Server date/time
-----------------
modelBuilder.Entity<Student>()
    .Property(s => s.CreatedDate)
    .HasDefaultValueSql("GETDATE()");
----------------------------------------------


Configure Precision     ---- Useful for Decimal values.
--------------------
Example
------
public decimal Salary { get; set; }

Configuration      -- Automatically stores current SQL Server date/time.
--------------      
modelBuilder.Entity<Employee>()
    .Property(e => e.Salary)
    .HasPrecision(18,2);   // DECIMAL(18,2) 
----------------------------------------------

Configure Table Name  (RENAME TABLE)  ---  1. If no value is provided, the table name will be Students (pluralized version of the entity name).
-------------------
By default
---------
Student
↓
Students

NOTE: You can change it.

modelBuilder.Entity<Student>()
    .ToTable("tblStudents");

SQL : tblStudents - Table name is changed to tblStudents
--------------------------------------------------------------

Specify Schema  ---  Creates  table with Admin Schema  Admin.tblStudents   
-----------------
modelBuilder.Entity<Student>()
    .ToTable("tblStudents","Admin");

-------------------------------------

Configure Column Name   -- (RENAME COLUMN NAME)  ---  1. If no value is provided, the column name will be StudentName (same as the property name).
---------------------
Instead of   
--------
StudentName
store as Student_Name

modelBuilder.Entity<Student>()
    .Property(s => s.StudentName)
    .HasColumnName("Student_Name");
----------------------------------------------


Configure Column Type
--------------------  
Example
---------
modelBuilder.Entity<Employee>()
    .Property(e => e.Salary)
    .HasColumnType("decimal(18,2)");
Another Example
----------------
.Property(e=>e.Phone)
.HasColumnType("varchar(20)");
----------------------------------------------

Configure Primary Key
--------------------
Convention
-------
Id or StudentId  --- EF automatically recognizes.

Otherwise
----------
modelBuilder.Entity<Student>()
    .HasKey(s => s.StudentId);
--------------------------------------------

Composite Primary Key    --- Useful in Many-to-Many tables
-----------------------
modelBuilder.Entity<StudentCourse>()
    .HasKey(sc => new
    {
        sc.StudentId,
        sc.CourseId
    });

--------------------------------------

Configure Alternate Key
------------------------
Unique key besides Primary Key.
-----------------------
modelBuilder.Entity<Student>()
    .HasAlternateKey(s => s.Email);

SQL
----
PRIMARY KEY
+
UNIQUE KEY
---------------------------------------------

Ignore Property   (Don't create a column.)
---------------
public string FullName
{
    get
    {
        return FirstName + " " + LastName;
    }
}

Configuration
---------------
modelBuilder.Entity<Student>()
    .Ignore(s => s.FullName);
-------------------------------------------------

Configure One-to-One
---------------------------
modelBuilder.Entity<Person>()
    .HasOne(p=>p.Passport)
    .WithOne(pp=>pp.Person)
    .HasForeignKey<Passport>(p=>p.PersonId);

Configure One-to-Many
-----------------------
modelBuilder.Entity<Department>()
    .HasMany(d=>d.Students)
    .WithOne(s=>s.Department)
    .HasForeignKey(s=>s.DepartmentId);


Configure Many-to-Many
-----------------------
modelBuilder.Entity<Student>()
    .HasMany(s=>s.Courses)
    .WithMany(c=>c.Students);


Summary Table
Configuration	        Fluent API Syntax
Cascade Delete	        .OnDelete(DeleteBehavior.Cascade)
Restrict Delete	        .OnDelete(DeleteBehavior.Restrict)
Set Null	            .OnDelete(DeleteBehavior.SetNull)
No Action	            .OnDelete(DeleteBehavior.NoAction)
Index	                .HasIndex(x => x.Email)
Unique Index	        .HasIndex(x => x.Email).IsUnique()
Composite Index	        .HasIndex(x => new { x.FirstName, x.LastName })
Required	            .Property(x => x.Name).IsRequired()
Max Length	            .Property(x => x.Name).HasMaxLength(50)
Default Value	        .Property(x => x.IsActive).HasDefaultValue(true)
SQL Default	            .Property(x => x.CreatedDate).HasDefaultValueSql("GETDATE()")
Precision	            .Property(x => x.Salary).HasPrecision(18,2)
Table Name	            .ToTable("tblStudents")
Schema	                .ToTable("tblStudents", "Admin")
Column Name	            .HasColumnName("Student_Name")
Column Type	            .HasColumnType("decimal(18,2)")
Primary Key	            .HasKey(x => x.StudentId)
Composite Key	        .HasKey(x => new { x.StudentId, x.CourseId })
Alternate Key	        .HasAlternateKey(x => x.Email)
Ignore Property	        .Ignore(x => x.FullName)
One-to-One	            .HasOne().WithOne()
One-to-Many	            .HasMany().WithOne()
Many-to-Many	        .HasMany().WithMany()

These are the Fluent API configurations you'll encounter most frequently in enterprise ASP.NET Core and EF Core applications. 
Mastering them will cover the vast majority of real-world model configuration scenarios.


---------------------------------------------

*/