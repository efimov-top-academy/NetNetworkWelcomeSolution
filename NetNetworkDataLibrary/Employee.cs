namespace NetNetworkDataLibrary
{
    public class Employee
    {
        public string Name { get; set; } = null!;
        public DateOnly BirthDate { get; set; }
        public decimal Salary { get; set; }

        public int Age 
            => DateOnly.FromDateTime(DateTime.Now).Year - BirthDate.Year;
    }
}
