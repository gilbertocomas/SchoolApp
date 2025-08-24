

namespace SchoolApp.DAL.Entities
{
    public sealed class Student : Person
    {
        public string? Code { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public string? Major { get; set; }
        public bool Deleted { get; set; }
    }
}
