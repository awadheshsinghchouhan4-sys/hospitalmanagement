using System.ComponentModel.DataAnnotations;

namespace hospitalmanagement.DTOs
{
    public class CreateDoctorDto
    {
        [Required]
        [StringLength(20)]
        public string DoctorCode { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Specialization { get; set; } = string.Empty;

        [Required]
        [Phone]
        public string Phone { get; set; } = string.Empty;

        [Required]
        [Range(1, 100000)]
        public decimal ConsultationFee { get; set; }

        public class DoctorResponseDto
        {
            public int DoctorId { get; set; }

            public string DoctorCode { get; set; } = string.Empty;

            public string FullName { get; set; } = string.Empty;

            public string Specialization { get; set; } = string.Empty;

            public string Phone { get; set; } = string.Empty;

            public decimal ConsultationFee { get; set; }

            public bool IsAvailable { get; set; }
        }
    }
}
