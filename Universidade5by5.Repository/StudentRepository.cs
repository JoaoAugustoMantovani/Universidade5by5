using Microsoft.Data.SqlClient;
using System.Data;
using Univerdade5by5.Models;
using Universidade5by5.Data;

namespace Universidade5by5.Repository
{
    public class StudentRepository
    {
        public SqlConnection Connection { get; set; }

        public StudentRepository()
        {
            Connection = ConnectionDB.CreateConnection();
            Connection.InfoMessage += (sender, e) => Console.WriteLine(e.Message);
        }

        public bool InsertStudent(Student student)
        {
            try
            {
                Connection.Open();
                
                string query = "INSERT INTO Aluno (RA, Nome, CPF) VALUES (@RA, @Nome, @CPF)";
                
                SqlCommand command = new SqlCommand(query, Connection);
                
                command.Parameters.AddWithValue("@RA", student.RA);
                command.Parameters.AddWithValue("@Nome", student.Name);
                command.Parameters.AddWithValue("@CPF", student.CPF);
                
                command.ExecuteNonQuery();
                
                return true;
            }
            catch (SqlException ex) 
            {
                if(ex.Number == 2627)
                {
                    Console.WriteLine("Aluno já cadastrado.");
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

        public bool InsertStudentByProcedure(Student student)
        {
            try
            {
                
                Connection.Open();
                //string query = "EXEC SP_CadastrarAluno @pRA, @pNome, @pCPF, @pTelefone, @pTipoTelefone";

                SqlCommand command = new SqlCommand("SP_CadastrarAluno", Connection) { 
                    CommandType = CommandType.StoredProcedure 
                };
                command.Parameters.AddWithValue("@pRA", student.RA);
                command.Parameters.AddWithValue("@pNome", student.Name);
                command.Parameters.AddWithValue("@pCPF", student.CPF);

                if(student.Phones.Count > 0)
                {
                    command.Parameters.AddWithValue("@pTelefone", student.Phones[0].Number);
                    command.Parameters.AddWithValue("@pTipoTelefone", student.Phones[0].Type);
                }
                else // null != NULL
                {
                    command.Parameters.AddWithValue("@pTelefone", DBNull.Value);
                    command.Parameters.AddWithValue("@pTipoTelefone", DBNull.Value);
                }

                command.ExecuteNonQuery();
                
                return true;
            }
            catch(SqlException ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                Connection.Close();
            }
        }

        public List<Student> GetAllStudents()
        {
            List<Student> students = new List<Student>();
            try
            {
                Connection.Open();
                string query = "SELECT RA, NOME, CPF, Tipo, Numero FROM Aluno A LEFT JOIN Telefone T ON A.RA = T.FK_Aluno";
                SqlCommand command = new SqlCommand(query, Connection);

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    int ra = reader.GetInt32(0);
                    string name = reader.GetString(1);
                    string cpf = reader.GetString(2);
                    string type = reader.IsDBNull(3) ? string.Empty : reader.GetString(3);
                    string number = reader.IsDBNull(4) ? string.Empty : reader.GetString(4);

                    List<Phone> phones = new List<Phone>();

                    if (!string.IsNullOrEmpty(number))
                    {
                        phones.Add(new Phone(number, type));
                    }

                    Student student = new Student(ra, name, cpf, phones);
                    students.Add(student);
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
            return students;
        }

        public List<Student> GetStudentsByTelephone(string telephone)
        {
            List<Student> students = new List<Student>();
            try
            {
                Connection.Open();
                string query = "SELECT RA, NOME, CPF, Tipo, Numero FROM Aluno A LEFT JOIN Telefone T ON A.RA = T.FK_Aluno WHERE T.Numero = @Numero";
                SqlCommand command = new SqlCommand(query, Connection);

                command.Parameters.Add("@Numero", SqlDbType.VarChar, 20).Value = telephone;

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    int ra = reader.GetInt32(0);
                    string name = reader.GetString(1);
                    string cpf = reader.GetString(2);
                    string type = reader.IsDBNull(3) ? string.Empty : reader.GetString(3);
                    string number = reader.IsDBNull(4) ? string.Empty : reader.GetString(4);

                    List<Phone> phones = new List<Phone>();

                    if (!string.IsNullOrEmpty(number))
                    {
                        phones.Add(new Phone(number, type));
                    }

                    Student student = new Student(ra, name, cpf, phones);
                    students.Add(student);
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
            return students;
        }

        public List<Student> GetStudentsByRA(int ra)
        {
            List<Student> students = new List<Student>();
            try
            {
                Connection.Open();
                string query = "SELECT RA, NOME, CPF, Tipo, Numero FROM Aluno A LEFT JOIN Telefone T ON A.RA = T.FK_Aluno WHERE A.RA = @RA";
                SqlCommand command = new SqlCommand(query, Connection);

                command.Parameters.Add("@RA", SqlDbType.VarChar, 20).Value = ra;

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    ra = reader.GetInt32(0);
                    string name = reader.GetString(1);
                    string cpf = reader.GetString(2);
                    string type = reader.IsDBNull(3) ? string.Empty : reader.GetString(3);
                    string number = reader.IsDBNull(4) ? string.Empty : reader.GetString(4);

                    List<Phone> phones = new List<Phone>();

                    if (!string.IsNullOrEmpty(number))
                    {
                        phones.Add(new Phone(number, type));
                    }

                    Student student = new Student(ra, name, cpf, phones);
                    students.Add(student);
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
            return students;
        }

        public bool UpdateStudent(int ra, string name)
        {
            try
            {
                Connection.Open();

                string query = "UPDATE Aluno SET Nome = @Nome WHERE Aluno.RA = @RA";

                SqlCommand command = new SqlCommand(query, Connection);

                command.Parameters.AddWithValue("@RA", ra);
                command.Parameters.AddWithValue("@Nome", name);
                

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

        public bool DeleteStudent(int ra)
        {
            try
            {
                Connection.Open();

                string query = "DELETE Aluno WHERE Aluno.RA = @RA";

                SqlCommand command = new SqlCommand(query, Connection);

                command.Parameters.AddWithValue("@RA", ra);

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
