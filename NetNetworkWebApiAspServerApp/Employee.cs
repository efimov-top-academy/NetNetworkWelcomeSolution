namespace NetNetworkWebApiAspServerApp
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public DateOnly BirthDate { get; set; }
        public decimal Salary { get; set; }

        public int Age
            => DateOnly.FromDateTime(DateTime.Now).Year - BirthDate.Year;

        public override string ToString()
        {
            return $"Name: {Name}, Birth Date: {BirthDate.ToLongDateString()} Salary: {Salary}";
        }
    }
}
