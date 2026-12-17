using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Univerdade5by5.Models
{
    public class Course
    {
        public string Name { get; set; }
        public string CourseCode { get; set; }
        public string Syllabus { get; set; }
        public int CourseLoad { get; set; }

        public Course(string name, string courseCode, string syllabus, int courseLoad)
        {
            Name = name;
            CourseCode = courseCode;
            Syllabus = syllabus;
            CourseLoad = courseLoad;
        }

        public override string ToString()
        {
            return $"Sigla: {CourseCode}\nNome: {Name}\nEmenda: {Syllabus}\nCarga Horária: {CourseLoad}\n\n";
        }
       }
}
