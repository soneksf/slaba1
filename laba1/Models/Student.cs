namespace UniversityApp.Models
{
    // Модель для СТВОРЕННЯ нового студента
    public class Student
    {
        public int StudentID { get; set; }
        public string Login { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string StudentCardID { get; set; }
    }
}