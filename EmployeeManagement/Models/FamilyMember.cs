namespace EmployeeManagement.Models
{
    public class FamilyMember
    {
        public int Id { get; set; }

        public int EmployeeId { get; set; }

        public string Name { get; set; }

        public string Relation { get; set; }

        public int Age { get; set; }

        public Employee Employee { get; set; }
    }
}