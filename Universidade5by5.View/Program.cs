using Univerdade5by5.Models;
using Universidade5by5.Repository;

//Console.WriteLine("Hello, World!");

//var s = new Student(0022, "Chuchu", "677067");
//var p = new Phone("129978765", "Residencial");
//s.Phones.Add(p);

StudentRepository studentRepository = new StudentRepository();

//studentRepository.InsertStudent(s);
//studentRepository.InsertStudentByProcedure(s);

//var students = studentRepository.GetStudentsByTelephone("123333333");

//var students = studentRepository.GetStudentsByRA(16);

var students = studentRepository.GetAllStudents();

foreach (var student in students)
{
    Console.WriteLine(student);
}