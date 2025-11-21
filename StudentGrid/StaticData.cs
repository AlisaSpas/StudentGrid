using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentGrid
{
    /// <summary>
    /// Class for all the static data in the app
    /// </summary>
    internal static class StaticData
    {
        /// <summary>
        ///Counts the last id created
        /// </summary>
        public static int IdCounter = 1;

        public static string[] Specialities = new string[]
        {
            "Informatics",
            "Information Systems and Technologies",
            "Art",
            "Psychology",
            "Law"
        };

        /// <summary>
        /// Static data for Degrees
        /// </summary>
        public static string[] Degrees = new string[]
        {
            "Masters",
            "Bachelor",
            "PhD"
        };

        /// <summary>
        /// Static data for Universities
        /// </summary>
        public static string[] Univerisies = new string[]
        {
            "New Bulgarian University",
            "University of Sofia",
            "Technical University of Sofia",
            "Medical University of Sofia",
            "Plovdiv University",
            "Medical University of Plovdiv",
            "Medical University of Pleven"
        };
    }
}
