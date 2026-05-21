using ViNgocHiep_2123110365.Data.Enums;

namespace ViNgocHiep_2123110365.Data.Entities
{
    public class Banner
    {
        public int Id { get; set; }

        public BannerPlacement Placement { get; set; } = BannerPlacement.HomeHero;
        public int DisplayOrder { get; set; } = 0;
        public bool IsActive { get; set; } = true;

        public string? Subtitle { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }

        public string? ImageUrl { get; set; }
        public string? VideoUrl { get; set; }

        public string? ButtonText { get; set; }
        public string? LinkUrl { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
    }
}