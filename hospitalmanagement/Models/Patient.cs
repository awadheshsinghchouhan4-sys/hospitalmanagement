namespace hospitalmanagement.Models
{
    public class Patient : Person
    {
        public DateTime DOB { get; set; }

        public string Gender { get; set; } = string.Empty;

        public string? Email { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; }

        // AGE CALCULATION IN DOMAIN MODEL
        public int Age
        {
            get
            {
                int age = DateTime.Today.Year - DOB.Year;

                if (DOB.Date > DateTime.Today.AddYears(-age))
                {
                    age--;
                }

                return age;
            }
        }
    }
}
