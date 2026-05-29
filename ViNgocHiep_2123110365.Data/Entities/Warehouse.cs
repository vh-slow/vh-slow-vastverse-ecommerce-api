using System.ComponentModel.DataAnnotations;

namespace ViNgocHiep_2123110365.Data.Entities
{
    public class Warehouse
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(255)]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string ContactName { get; set; } = string.Empty;

        [Required, MaxLength(20)]
        public string ContactPhone { get; set; } = string.Empty;

        [Required]
        public string AddressDetail { get; set; } = string.Empty;

        public int ProvinceId { get; set; }
        public int DistrictId { get; set; }

        [MaxLength(50)]
        public string WardCode { get; set; } = string.Empty;

        public bool IsActive { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        public DateTime? DeletedAt { get; set; }
    }
}