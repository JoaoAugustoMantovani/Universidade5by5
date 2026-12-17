using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Univerdade5by5.Models;
using Universidade5by5.Data;

namespace Universidade5by5.Repository
{
    public class EnrollmentCourseRepository
    {
        public SqlConnection Connection { get; set; }

        public EnrollmentCourseRepository()
        {
            Connection = ConnectionDB.CreateConnection();
            Connection.InfoMessage += (sender, e) => Console.WriteLine(e.Message);
        }

        public bool InsertGrade1(int enrollmentCourseId, decimal grade)
        {
            try
            {
                Connection.Open();

                const string query = "UPDATE DisciplinaMatricula SET Nota1 = @Nota WHERE ID = @Id;";

                using SqlCommand command = new SqlCommand(query, Connection);
                command.Parameters.Add("@Id", SqlDbType.Int).Value = enrollmentCourseId;

                SqlParameter nota = command.Parameters.Add("@Nota", SqlDbType.Decimal);
                nota.Precision = 4;
                nota.Scale = 2;
                nota.Value = grade;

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

        public bool InsertGrade2(int enrollmentCourseId, decimal grade)
        {
            try
            {
                Connection.Open();

                const string query = "UPDATE DisciplinaMatricula SET Nota2 = @Nota WHERE ID = @Id;";

                using SqlCommand command = new SqlCommand(query, Connection);
                command.Parameters.Add("@Id", SqlDbType.Int).Value = enrollmentCourseId;

                SqlParameter nota = command.Parameters.Add("@Nota", SqlDbType.Decimal);
                nota.Precision = 4;
                nota.Scale = 2;
                nota.Value = grade;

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

        public bool InsertSubstituteGrade(int enrollmentCourseId, decimal grade)
        {
            try
            {
                Connection.Open();

                const string query = " UPDATE DisciplinaMatricula SET SUB = @Nota WHERE ID = @Id;";

                using SqlCommand command = new SqlCommand(query, Connection);
                command.Parameters.Add("@Id", SqlDbType.Int).Value = enrollmentCourseId;

                SqlParameter nota = command.Parameters.Add("@Nota", SqlDbType.Decimal);
                nota.Precision = 4;
                nota.Scale = 2;
                nota.Value = grade;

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

        public bool InsertEnrollmentCourse(EnrollmentCourse enrollmentCourse)
        {
            try
            {
                Connection.Open();

                const string query = "INSERT INTO DisciplinaMatricula (FK_Matricula, FK_Disciplina) VALUES (@MatriculaId, @Sigla);";

                using SqlCommand command = new SqlCommand(query, Connection);

                command.Parameters.Add("@MatriculaId", SqlDbType.Int).Value = enrollmentCourse.EnrollmentId;
                command.Parameters.Add("@Sigla", SqlDbType.Char, 2).Value = enrollmentCourse.CourseCode;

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
    }
}
