namespace UniversityApp.Models
{
    // Модель для ЧИТАННЯ даних з View 'vw_ActiveStudents'
    public class StudentDetails
    {
        public int StudentID { get; set; }
        public string StudentCardID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string GroupName { get; set; }
        public string ProgramName { get; set; }
        public string FacultyName { get; set; } // Я додав це поле, воно є у View
    }
}