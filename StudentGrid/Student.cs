using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentGrid
{
    /// <summary>
    /// Entity for student
    /// </summary>
    public class Student
    {
        /// <summary>
        /// Id of the row
        /// </summary>
        [Browsable(false)]
        public int Id { get; set; }

        /// <summary>
        /// Faculty number of student
        /// </summary>
        public string FacultyNo { get; set; }

        /// <summary>
        /// Fist name for student
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Second name for student
        /// </summary>
        public string SecondName { get; set; }

        /// <summary>
        /// surname for student
        /// </summary>
        public string Surname { get; set; }

        /// <summary>
        /// Speciality of a student
        /// </summary>
        public string Speciality { get; set; }

        /// <summary>
        /// Semester of student
        /// </summary>
        public int Semester { get; set; }

        /// <summary>
        /// Readonly course of student
        /// </summary>
        public int Course => (Semester + 1) / 2;

        /// <summary>
        /// Students University
        /// </summary>
        public string University { get; set; }

        /// <summary>
        /// Students Speciality Degree
        /// </summary>
        public string Degree { get; set; }
    }
}
