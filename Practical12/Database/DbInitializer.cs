using System;
using System.Configuration;
using System.Data.SqlClient;

namespace Practical12.Database
{
    public static class DbInitializer
    {
        public static void Initialize()
        {
            string MasterConn = ConfigurationManager.ConnectionStrings["MasterConnection"].ConnectionString;
            string DefaultConn = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

            // Creating Database if it doesn't exist
            using (var conn = new SqlConnection(MasterConn))
            {
                conn.Open();
                var DbCmd = new SqlCommand("SELECT db_id('Practical12DB')", conn);
                if (DbCmd.ExecuteScalar() == DBNull.Value)
                {
                    new SqlCommand("CREATE DATABASE Practical12DB", conn).ExecuteNonQuery();
                }
            }

            // Creating Tables, Indexes, Views, and Stored Procedures
            using (var conn = new SqlConnection(DefaultConn))
            {
                conn.Open();

                // Helper to run scripts safely
                void ExecuteSql(string sql)
                {
                    try 
                    { 
                        new SqlCommand(sql, conn).ExecuteNonQuery();
                    } 
                    catch 
                    {
                        // Nothing because it already exists.
                    }
                }

                // Using ExecuteSql insted of raw SQL to avoid errors if objects already exist. 
                // ExecuteSql will attempt to create the object and ignore errors if it already exists
                // ensuring idempotent initialization.
                // ExecuteSql is modern approach rather than using IF NOT EXISTS checks
                // as it simplifies the code.
                // Test 1
                ExecuteSql(@"
                    IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='EmployeeTest1' AND xtype='U')
                    CREATE TABLE EmployeeTest1 (
                        Id INT PRIMARY KEY IDENTITY(1,1),
                        FirstName VARCHAR(50) NOT NULL,
                        MiddleName VARCHAR(50) NULL,
                        LastName VARCHAR(50) NOT NULL,
                        DOB DATE NOT NULL,
                        MobileNumber VARCHAR(10) NOT NULL,
                        Address VARCHAR(100) NULL
                    )");

                // Test 2
                ExecuteSql(@"
                    IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='EmployeeTest2' AND xtype='U')
                    CREATE TABLE EmployeeTest2 (
                        Id INT PRIMARY KEY IDENTITY(1,1),
                        FirstName VARCHAR(50) NOT NULL,
                        MiddleName VARCHAR(50) NULL,
                        LastName VARCHAR(50) NOT NULL,
                        DOB DATE NOT NULL,
                        MobileNumber VARCHAR(10) NOT NULL,
                        Address VARCHAR(100) NULL,
                        Salary DECIMAL(18,2) NOT NULL
                    )");

                // Test 3
                ExecuteSql(@"
                    IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Designation' AND xtype='U')
                    CREATE TABLE Designation (
                        Id INT PRIMARY KEY IDENTITY(1,1),
                        Designation VARCHAR(50) NOT NULL
                    )");

                ExecuteSql(@"
                    IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='EmployeeTest3' AND xtype='U')
                    CREATE TABLE EmployeeTest3 (
                        Id INT PRIMARY KEY IDENTITY(1,1),
                        FirstName VARCHAR(50) NOT NULL,
                        MiddleName VARCHAR(50) NULL,
                        LastName VARCHAR(50) NOT NULL,
                        DOB DATE NOT NULL,
                        MobileNumber VARCHAR(10) NOT NULL,
                        Address VARCHAR(100) NULL,
                        Salary DECIMAL(18,2) NOT NULL,
                        DesignationId INT NULL FOREIGN KEY REFERENCES Designation(Id)
                    )");

                // Indexes
                ExecuteSql("CREATE NONCLUSTERED INDEX IX_DesignationId ON EmployeeTest3(DesignationId)");

                // Views
                ExecuteSql(@"
                    CREATE OR ALTER VIEW vw_EmployeeTest3Details AS
                    SELECT e.Id, e.FirstName, e.MiddleName, e.LastName, d.Designation, e.DOB, e.MobileNumber, e.Address, e.Salary
                    FROM EmployeeTest3 e LEFT JOIN Designation d ON e.DesignationId = d.Id");

                // SP for Test 3
                ExecuteSql(@"
                    CREATE OR ALTER PROCEDURE sp_InsertDesignation
                        @Designation VARCHAR(50)
                    AS BEGIN
                        INSERT INTO Designation (Designation) VALUES (@Designation)
                    END");

                ExecuteSql(@"
                    CREATE OR ALTER PROCEDURE sp_InsertEmployee
                        @FirstName VARCHAR(50), @MiddleName VARCHAR(50), @LastName VARCHAR(50),
                        @DOB DATE, @Mobile VARCHAR(10), @Address VARCHAR(100), @Salary DECIMAL(18,2), @DesigId INT
                    AS BEGIN
                        INSERT INTO EmployeeTest3 (FirstName, MiddleName, LastName, DOB, MobileNumber, Address, Salary, DesignationId)
                        VALUES (@FirstName, @MiddleName, @LastName, @DOB, @Mobile, @Address, @Salary, @DesigId)
                    END");

                ExecuteSql(@"
                    CREATE OR ALTER PROCEDURE sp_GetEmployeesOrderedByDOB
                    AS BEGIN
                        SELECT * FROM vw_EmployeeTest3Details ORDER BY DOB ASC
                    END");

                ExecuteSql(@"
                    CREATE OR ALTER PROCEDURE sp_GetEmployeesByDesignationId
                        @DesigId INT
                    AS BEGIN
                        SELECT Id, FirstName, MiddleName, LastName, DOB, MobileNumber, Address, Salary 
                        FROM EmployeeTest3 WHERE DesignationId = @DesigId ORDER BY FirstName ASC
                    END");
            }
        }
    }
}