using System;
using System.Collections.Generic;
using System.Text;

namespace Univerdade5by5.Models
{
    public class Enrollment
    {
        public int ID { get; set; }
        public int Year  { get; set; }
        public int Semester { get; set; }
        public char? Status { get; set; }

        public Enrollment(int iD, int year, int semester, char? status)
        {
            ID = iD;
            Year = year;
            Semester = semester;
            Status = status;
        }
    }
}
