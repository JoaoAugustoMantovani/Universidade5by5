using Microsoft.Data.SqlClient;
using System.Data;
using Univerdade5by5.Models;
using Universidade5by5.Data;

namespace Universidade5by5.Repository
{
    public class CourseRepository
    {
        public SqlConnection Connection { get; set; }

        public CourseRepository()
        {
            Connection = ConnectionDB.CreateConnection();
            Connection.InfoMessage += (sender, e) => Console.WriteLine(e.Message);
        }

        public bool InsertCourse(Course course)
        {
            try
            {
                Connection.Open();

                string query = "INSERT INTO Disciplina (SIGLA, NOME, EMENTA, CARGA_HORARIA) VALUES (@Sigla, @Nome, @Ementa, @CargaHoraria)";

                SqlCommand command = new SqlCommand(query, Connection);

                command.Parameters.AddWithValue("@Sigla", course.CourseCode);
                command.Parameters.AddWithValue("@Nome", course.Name);
                command.Parameters.AddWithValue("@Ementa", course.Syllabus);
                command.Parameters.AddWithValue("@CargaHoraria", course.CourseLoad);

                command.ExecuteNonQuery();

                return true;
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627)
                {
                    Console.WriteLine("Disciplina já cadastrada.");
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
        }

        public List<Course> GetAllCourses()
        {
            List<Course> courses = new List<Course>();
            try
            {
                Connection.Open();
                string query = "SELECT Sigla, Nome, Emenda, Carga_Horaria FROM Disciplina";
                SqlCommand command = new SqlCommand(query, Connection);

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    string coursecode = reader.GetString(0);
                    string name = reader.GetString(1);
                    string syllabus = reader.GetString(2);
                    int courseload = reader.GetInt32(3);

                    Course course = new Course(name, coursecode, syllabus, courseload);
                    courses.Add(course);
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
            return courses;
        }

        public List<Course> GetCourseByCourseCode(string coursecode)
        {
            List<Course> courses = new List<Course>();
            try
            {
                Connection.Open();
                string query = "SELECT Sigla, Nome, Ementa, Carga_Horaria FROM Disciplina WHERE Disciplina.Sigla = @Sigla";
                SqlCommand command = new SqlCommand(query, Connection);

                command.Parameters.Add("@Sigla", SqlDbType.VarChar, 20).Value = coursecode;

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    coursecode = reader.GetString(0);
                    string name = reader.GetString(1);
                    string syllabus = reader.GetString(2);
                    int courseload = reader.GetInt32(3);

                    Course course = new Course(name, coursecode, syllabus, courseload);
                    courses.Add(course);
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
            return courses;
        }

        public bool UpdateCourse(int coursecode, string name, string syllabus, int courseload)
        {
            try
            {
                Connection.Open();

                string query = "UPDATE Disciplina SET Nome = @Nome, Ementa = @Emenda, Carga_Horaria = @CargaHoraria WHERE Disciplina.Sigla = @Sigla";

                SqlCommand command = new SqlCommand(query, Connection);

                command.Parameters.AddWithValue("@Sigla", coursecode);
                command.Parameters.AddWithValue("@Nome", name);
                command.Parameters.AddWithValue("@Emenda", syllabus);
                command.Parameters.AddWithValue("@CargaHoraria", courseload);


                command.ExecuteNonQuery();

                return true;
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
