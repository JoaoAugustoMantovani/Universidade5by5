using System;
using System.Collections.Generic;
using System.Text;

namespace Univerdade5by5.Models
{
    public class EnrollmentCourse
    {
        public int ID { get; set; }
        public int EnrollmentId { get; set; }
        public string CourseCode { get; set; }
        public decimal? Grade1 { get; set; }
        public decimal? Grade2 { get; set; }
        public decimal? SubstituteGrade { get; set; }
        public int Absences { get; set; }

        public EnrollmentCourse(int enrollmentId, string courseCode)
        {
            EnrollmentId = enrollmentId;
            CourseCode = courseCode;
        }
    }
}
