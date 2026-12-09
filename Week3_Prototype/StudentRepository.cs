using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Week3_Prototype
{
    public class StudentRepository
    {
        private readonly string connectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=StudentRecordsDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;Connect Timeout=5;"; public void TestConnection()
        {
            using var connection =
                new SqlConnection(connectionString);

            connection.Open();
        }

        public DataTable GetAll()
        {
            using var connection =
                new SqlConnection(connectionString);

            const string sql =
                "SELECT StudentId, FullName, Course, YearLevel " +
                "FROM dbo.Students ORDER BY StudentId";

            using var command =
                new SqlCommand(sql, connection);

            using var adapter =
                new SqlDataAdapter(command);

            var table = new DataTable();
            adapter.Fill(table);

            return table;
        }

        public int Add(string fullName, string course,
                       int yearLevel)
        {
            using var connection =
                new SqlConnection(connectionString);

            const string sql =
                "INSERT INTO dbo.Students " +
                "(FullName, Course, YearLevel) " +
                "VALUES (@FullName, @Course, @YearLevel)";

            using var command =
                new SqlCommand(sql, connection);

            AddStudentParameters(
                command, fullName, course, yearLevel);

            connection.Open();
            return command.ExecuteNonQuery();
        }

        public int Update(int studentId, string fullName,
                          string course, int yearLevel)
        {
            using var connection =
                new SqlConnection(connectionString);

            const string sql =
                "UPDATE dbo.Students SET " +
                "FullName = @FullName, " +
                "Course = @Course, " +
                "YearLevel = @YearLevel " +
                "WHERE StudentId = @StudentId";

            using var command =
                new SqlCommand(sql, connection);

            AddStudentParameters(
                command, fullName, course, yearLevel);

            command.Parameters.Add(
                "@StudentId", SqlDbType.Int).Value = studentId;

            connection.Open();
            return command.ExecuteNonQuery();
        }

        public int Delete(int studentId)
        {
            using var connection =
                new SqlConnection(connectionString);

            const string sql =
                "DELETE FROM dbo.Students " +
                "WHERE StudentId = @StudentId";

            using var command =
                new SqlCommand(sql, connection);

            command.Parameters.Add(
                "@StudentId", SqlDbType.Int).Value = studentId;

            connection.Open();
            return command.ExecuteNonQuery();
        }

        private static void AddStudentParameters(
            SqlCommand command, string fullName,
            string course, int yearLevel)
        {
            command.Parameters.Add(
                "@FullName", SqlDbType.NVarChar, 100)
                .Value = fullName;

            command.Parameters.Add(
                "@Course", SqlDbType.NVarChar, 20)
                .Value = course;

            command.Parameters.Add(
                "@YearLevel", SqlDbType.Int)
                .Value = yearLevel;
        }
    }
}