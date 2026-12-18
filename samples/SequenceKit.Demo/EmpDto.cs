using System;

namespace SequenceKit.Demo
{
    public class EmployeeDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Department {  get; set; } = string.Empty;
        public override string ToString()
        {
            return string.Format($"" +
                    $"{Id}\t" +
                    $" {String.Concat(LastName, ", ", FirstName).PadRight(15, ' ')}\t" +
                    $"{Department}");
        }
    }
}
