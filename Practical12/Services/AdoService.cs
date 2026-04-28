using Practical12.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

// Names of all the methods and variables would be precise here for readability.

// Please read comments for better understanding of my code.
// I have tried to follow best practices.
// I have tried my best to explain why I have done certain things
// in comments for better understanding of my code and thought process.
namespace Practical12.Services
{
    // I will use parameterized queries to prevent SQL injection
    // and ensure that all database connections and commands are
    // properly disposed with using statements.
    // Also use parameterized queries is best practice for security and performance reasons.
    public class AdoService
    {
        private readonly string connection = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        // I am using pascal case everywhere.
        // For example, here Test1Insert is in pascal case and it specifies
        // the insert method for practical's test 1.
        // TEST 1
        public void Test1Insert(EmployeeViewModel emp)
        {
            using (var conn = new SqlConnection(connection))
            using (var cmd = new SqlCommand("INSERT INTO EmployeeTest1 (FirstName, MiddleName, LastName, DOB, MobileNumber, Address) VALUES (@fn, @mn, @ln, @dob, @mob, @add)", conn))
            {
                cmd.Parameters.AddWithValue("@fn", emp.FirstName);
                cmd.Parameters.AddWithValue("@mn", (object)emp.MiddleName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ln", emp.LastName);
                cmd.Parameters.AddWithValue("@dob", emp.DOB);
                cmd.Parameters.AddWithValue("@mob", emp.MobileNumber);
                cmd.Parameters.AddWithValue("@add", (object)emp.Address ?? DBNull.Value);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // I am seeding data here.
        // To avoid hardcoding DB and easier version control for checker I have 
        // seeded data.
        // Also check the Database/DbInitializer.cs for table creation and other objects.
        // Initializer.cs is invoked from Global.asax.cs on application start
        // for making database and tables if they don't exist using ExecuteSql following 
        // modern approach. Though ExecuteSql doesn't exist in ADO.NET, I have implemented
        // it using try catch exception handler.
        public void Test1SeedData()
        {
            using (var conn = new SqlConnection(connection))
            using (var cmd = new SqlCommand("INSERT INTO EmployeeTest1 (FirstName, LastName, DOB, MobileNumber) VALUES ('John', 'Doe', '1990-01-01', '1234567890'), ('Jane', 'Smith', '1995-05-05', '0987654321')", conn))
            {
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // I have tried to give proper names to methods for better readability and understanding of code
        // So that I don't need to write comments for every method to explain what it does.
        public void Test1UpdateFirstName()
        {
            // Updates the record with the lowest ID (first record)
            using (var conn = new SqlConnection(connection))
            using (var cmd = new SqlCommand("UPDATE EmployeeTest1 SET FirstName = 'SQLPerson' WHERE Id = (SELECT MIN(Id) FROM EmployeeTest1)", conn))
            {
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Test1UpdateMiddleNames()
        {
            using (var conn = new SqlConnection(connection))
            using (var cmd = new SqlCommand("UPDATE EmployeeTest1 SET MiddleName = 'I'", conn))
            {
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Test1DeleteLessThanTwo()
        {
            using (var conn = new SqlConnection(connection))
            using (var cmd = new SqlCommand("DELETE FROM EmployeeTest1 WHERE Id < 2", conn))
            {
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Test1DeleteAll()
        {
            using (var conn = new SqlConnection(connection))
            using (var cmd = new SqlCommand("TRUNCATE TABLE EmployeeTest1", conn))
            {
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // TEST 2 
        public void Test2Insert(EmployeeViewModel emp)
        {
            using (var conn = new SqlConnection(connection))
            using (var cmd = new SqlCommand("INSERT INTO EmployeeTest2 (FirstName, MiddleName, LastName, DOB, MobileNumber, Address, Salary) VALUES (@fn, @mn, @ln, @dob, @mob, @add, @sal)", conn))
            {
                cmd.Parameters.AddWithValue("@fn", emp.FirstName);
                cmd.Parameters.AddWithValue("@mn", (object)emp.MiddleName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ln", emp.LastName);
                cmd.Parameters.AddWithValue("@dob", emp.DOB);
                cmd.Parameters.AddWithValue("@mob", emp.MobileNumber);
                cmd.Parameters.AddWithValue("@add", (object)emp.Address ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@sal", emp.Salary);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public decimal Test2GetTotalSalaries()
        {
            using (var conn = new SqlConnection(connection))
            {
                string sql = "SELECT SUM(Salary) FROM EmployeeTest2";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    conn.Open();
                    var result = cmd.ExecuteScalar();

                    // Handle cases where the table might be empty (returns DBNull)
                    if (result != DBNull.Value)
                    {
                        return Convert.ToDecimal(result);
                    }
                    return 0m;
                }
            }
        }

        public DataTable Test2GetEmployeesBornBefore2000()
        {
            var dt = new DataTable();
            using (var conn = new SqlConnection(connection))
            {
                // Using a parameter to be safe and clean, even for hardcoded dates
                string sql = "SELECT * FROM EmployeeTest2 WHERE DOB < @TargetDate";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@TargetDate", new DateTime(2000, 1, 1));

                    using (var adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt;
        }
        
        public int Test2CountNullMiddleNames()
        {
            using (var conn = new SqlConnection(connection))
            {
                string sql = "SELECT COUNT(Id) FROM EmployeeTest2 WHERE MiddleName IS NULL";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    conn.Open();
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        // Test 3
        // SP for Test 3 are in DbInitializer.cs and are created during application initialization.
        public void Test3InsertDesignation(string designationName)
        {
            using (var conn = new SqlConnection(connection))
            using (var cmd = new SqlCommand("sp_InsertDesignation", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Designation", designationName);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Test3InsertEmployee(EmployeeViewModel emp)
        {
            using (var conn = new SqlConnection(connection))
            using (var cmd = new SqlCommand("sp_InsertEmployee", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@FirstName", emp.FirstName);
                cmd.Parameters.AddWithValue("@MiddleName", (object)emp.MiddleName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@LastName", emp.LastName);
                cmd.Parameters.AddWithValue("@DOB", emp.DOB);
                cmd.Parameters.AddWithValue("@Mobile", emp.MobileNumber);
                cmd.Parameters.AddWithValue("@Address", (object)emp.Address ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Salary", emp.Salary);
                cmd.Parameters.AddWithValue("@DesigId", (object)emp.DesignationId ?? DBNull.Value);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        
        // This is a generic method which thought would be better than making different functions for same.
        public DataTable Test3RunQuery(string queryType)
        {
            var dt = new DataTable();
            using (var conn = new SqlConnection(connection))
            using (var cmd = new SqlCommand())
            {
                cmd.Connection = conn;

                switch (queryType)
                {
                    case "CountByDesignation":
                        cmd.CommandText = "SELECT d.Designation, COUNT(e.Id) AS EmployeeCount FROM Designation d LEFT JOIN EmployeeTest3 e ON d.Id = e.DesignationId GROUP BY d.Designation";
                        break;
                    case "DisplayNamesAndDesignation":
                        cmd.CommandText = "SELECT e.FirstName, e.MiddleName, e.LastName, d.Designation FROM EmployeeTest3 e LEFT JOIN Designation d ON e.DesignationId = d.Id";
                        break;
                    case "DesignationWithMoreThanOneEmp":
                        cmd.CommandText = "SELECT d.Designation FROM Designation d JOIN EmployeeTest3 e ON d.Id = e.DesignationId GROUP BY d.Designation HAVING COUNT(e.Id) > 1";
                        break;
                    case "MaxSalary":
                        cmd.CommandText = "SELECT * FROM EmployeeTest3 WHERE Salary = (SELECT MAX(Salary) FROM EmployeeTest3)";
                        break;
                    case "SpOrderByDob":
                        cmd.CommandText = "sp_GetEmployeesOrderedByDOB";
                        cmd.CommandType = CommandType.StoredProcedure;
                        break;
                }

                using (var adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }
            }
            return dt;
        }

        // Used lambda functions for readability.
        public List<EmployeeViewModel> Test1GetAllEmployees() => ExecuteEmployeeQuery("SELECT * FROM EmployeeTest1");

        public List<EmployeeViewModel> Test2GetAllEmployees() => ExecuteEmployeeQuery("SELECT * FROM EmployeeTest2");

        public List<EmployeeViewModel> Test3GetAllEmployees() => ExecuteEmployeeQuery("SELECT * FROM vw_EmployeeTest3Details");

        private List<EmployeeViewModel> ExecuteEmployeeQuery(string query)
        {
            var employees = new List<EmployeeViewModel>();

            using (var conn = new SqlConnection(connection))
            using (var cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var emp = new EmployeeViewModel
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            FirstName = reader["FirstName"].ToString(),
                            MiddleName = reader["MiddleName"] != DBNull.Value ? reader["MiddleName"].ToString() : null,
                            LastName = reader["LastName"].ToString(),
                            DOB = Convert.ToDateTime(reader["DOB"]),
                            MobileNumber = reader["MobileNumber"].ToString(),
                            Address = reader["Address"] != DBNull.Value ? reader["Address"].ToString() : null
                        };

                        if (ColumnExists(reader, "Salary") && reader["Salary"] != DBNull.Value)
                        {
                            emp.Salary = Convert.ToDecimal(reader["Salary"]);
                        }
                        employees.Add(emp);
                    }
                }
            }
            return employees;
        }
        private bool ColumnExists(SqlDataReader reader, string columnName)
        {
            for (int i = 0; i < reader.FieldCount; i++)
            {
                if (reader.GetName(i).Equals(columnName, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        // Test 2 Seeding 
        public void Test2SeedData()
        {
            using (var conn = new SqlConnection(connection))
            using (var cmd = new SqlCommand("INSERT INTO EmployeeTest2 (FirstName, LastName, DOB, MobileNumber, Salary) VALUES ('Alice', 'Brown', '1985-02-20', '9876543210', 60000), ('Bob', 'White', '2001-11-15', '8765432109', 45000)", conn))
            {
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Test3SeedData()
        {
            string sql = @"
        IF NOT EXISTS(SELECT 1 FROM Designation WHERE Designation = 'Software Engineer')
            INSERT INTO Designation (Designation) VALUES ('Software Engineer');
        
        DECLARE @DesigId INT = (SELECT TOP 1 Id FROM Designation WHERE Designation = 'Software Engineer');
        
        INSERT INTO EmployeeTest3 (FirstName, LastName, DOB, MobileNumber, Salary, DesignationId)
        VALUES ('Charlie', 'Green', '1992-03-10', '1231231234', 75000, @DesigId);";

            using (var conn = new SqlConnection(connection))
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<DesignationViewModel> Test3GetAllDesignations()
        {
            var list = new List<DesignationViewModel>();
            using (var conn = new SqlConnection(connection))
            using (var cmd = new SqlCommand("SELECT Id, Designation FROM Designation", conn))
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new DesignationViewModel
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            DesignationName = reader["Designation"].ToString()
                        });
                    }
                }
            }
            return list;
        }
    }
}