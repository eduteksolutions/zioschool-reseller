
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ZioReseller.Models.Database
{
    [Table("Resellers")]
    public class Reseller
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ResellerID { get; set; }

        public string? ResellerCode { get; set; }

        public string? ResellerName { get; set; }

        public string? Mobile { get; set; }

        public string? Email { get; set; }

        public string? PasswordHash { get; set; }

        public string? Address { get; set; }

        public string? City { get; set; }

        public string? State { get; set; }

        public string? Country { get; set; }

        public string? CommissionType { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? CommissionValue { get; set; }

        public string? Status { get; set; }

        public DateTime? JoiningDate { get; set; }

        public DateTime? CreatedDate { get; set; }
    }
}
