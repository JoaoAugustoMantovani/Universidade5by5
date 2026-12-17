using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Univerdade5by5.Models;
using Universidade5by5.Data;

namespace Universidade5by5.Repository
{
    public class EnrollmentRepository
    {

        public SqlConnection Connection { get; set; }

        public EnrollmentRepository()
        {
            Connection = ConnectionDB.CreateConnection();
            Connection.InfoMessage += (sender, e) => Console.WriteLine(e.Message);
        }
        public bool InsertEnrollment(Enrollment enrollment, int Ra, string sigla)
        {
            try
            {
                Connection.Open();

                string query = "INSERT INTO Matricula (ID, ANO, SEMESTRE, STATUS, FK_Aluno) VALUES (@Id, @Ano, @Semestre, @Status, @Ra);";

                using SqlCommand command = new SqlCommand(query, Connection);

                command.Parameters.Add("@Id", SqlDbType.Int).Value = enrollment.ID;
                command.Parameters.Add("@Ano", SqlDbType.Int).Value = enrollment.Year;
                command.Parameters.Add("@Semestre", SqlDbType.Int).Value = enrollment.Semester;
                command.Parameters.Add("@Status", SqlDbType.Char, 1).Value = enrollment.Status.HasValue ? enrollment.Status.Value.ToString() : DBNull.Value;
                command.Parameters.Add("@Ra", SqlDbType.Int).Value = Ra;

                if (command.ExecuteNonQuery() <= 0)
                {
                    return false;
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627)
                {
                    Console.WriteLine("Matrícula já cadastrada.");
                }
                else
                {
                    Console.WriteLine(ex.Message);
                }

                return false;
            }
            finally
            {
                Connection.Close();
            }

            var enrollmentCourse = new EnrollmentCourse(enrollment.ID, sigla);
            var enrollmentCourseRepository = new EnrollmentCourseRepository();

            return enrollmentCourseRepository.InsertEnrollmentCourse(enrollmentCourse);
        }

        public bool UpdateEnrollment(Enrollment enrollment, int Ra)
        {
            try
            {
                Connection.Open();

                string query = "UPDATE dbo.Matricula SET ANO = @Ano, SEMESTRE = @Semestre, STATUS = @Status, FK_Aluno = @Ra WHERE ID = @Id;";

                using SqlCommand command = new SqlCommand(query, Connection);

                command.Parameters.Add("@Id", SqlDbType.Int).Value = enrollment.ID;
                command.Parameters.Add("@Ano", SqlDbType.Int).Value = enrollment.Year;
                command.Parameters.Add("@Semestre", SqlDbType.Int).Value = enrollment.Semester;
                command.Parameters.Add("@Status", SqlDbType.Char, 1).Value =
                    (object?)enrollment.Status?.ToString() ?? DBNull.Value;
                command.Parameters.Add("@Ra", SqlDbType.Int).Value = Ra;

                return command.ExecuteNonQuery() > 0;
            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                Connection.Close();
            }
        }

        public bool DeleteEnrollment(int id)
        {
            try
            {
                Connection.Open();

                string query = "DELETE FROM dbo.Matricula WHERE ID = @Id;";

                using SqlCommand command = new SqlCommand(query, Connection);
                command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

                return command.ExecuteNonQuery() > 0;
            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                Connection.Close();
            }
        }

        public List<Enrollment> GetAllEnrollments()
        {
            List<Enrollment> enrollments = new List<Enrollment>();

            try
            {
                Connection.Open();

                string query = "SELECT ID, ANO, SEMESTRE, STATUS FROM dbo.Matricula";
                using SqlCommand command = new SqlCommand(query, Connection);
                using SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    int id = reader.GetInt32(0);
                    int year = reader.GetInt32(1);
                    int semester = reader.GetInt32(2);
                    char? status = reader.IsDBNull(3) ? null : reader.GetString(3)[0];

                    Enrollment enrollment = new Enrollment(id, year, semester, status);
                    enrollments.Add(enrollment);
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Connection.Close();
            }

            return enrollments;
        }
    }
}
