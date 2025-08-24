


namespace SchoolApp.DAL.Entities
{
    public sealed class Instructor : Person
    {
        public DateTime HireDate { get; set; }
        public string? Department { get; set; }
        public string? OfficeNumber { get; set; }
    }
}
