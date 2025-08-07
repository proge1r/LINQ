namespace Employees
{
    public class Employee
    {
        public string FullName { get; set; }
        public string Position { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public decimal Salary { get; set; }

        public override string ToString()
        {
            return $"""
            ФИО: {FullName}
            Должность: {Position}
            Телефон: {Phone}
            Email: {Email}
            Зарплата: {Salary:C}
            """;
        }
    }
}
