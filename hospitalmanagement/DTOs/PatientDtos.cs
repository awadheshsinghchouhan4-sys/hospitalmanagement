using System.ComponentModel.DataAnnotations;

namespace hospitalmanagement.DTOs
{
    public class CreatePatientDto
    {
        [Required]
        public string Code { get; set; } = string.Empty;

        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        public DateTime DOB { get; set; }

        [Required]
        public string Gender { get; set; } = string.Empty;

        [Required]
        [Phone]
        public string PhoneNumber { get; set; } = string.Empty;

        [EmailAddress]
        public string? Email { get; set; }
    }

    public class UpdatePatientDto
    {
        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        public DateTime DOB { get; set; }

        [Required]
        public string Gender { get; set; } = string.Empty;

        [Required]
        [Phone]
        public string PhoneNumber { get; set; } = string.Empty;

        [EmailAddress]
        public string? Email { get; set; }
    }

    public class PatientResponseDto
    {
        public int Id { get; set; }

        public string Code { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        public DateTime DOB { get; set; }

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

        public string Gender { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string? Email { get; set; }

        public bool IsActive { get; set; }
    }
}
