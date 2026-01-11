using System.ComponentModel.DataAnnotations;

namespace T_LevelGrades.Models
{
    public class StudentGrade
    {
        
        public string Name { get; set; }
        public int ExamGrade { get; set; }
        public int ESPGrade { get; set; }
        public string OSGrade { get; set; }

        public string Grade { get; set; }
    }
}
