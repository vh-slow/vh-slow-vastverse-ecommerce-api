namespace ViNgocHiep_2123110365.Services.DTOs.Responses.Banners
{
    public class BannerResponse
    {
        public int Id { get; set; }
        public string Placement { get; set; } = string.Empty;
        public int PlacementId { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }

        public string? Subtitle { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }

        public string? ImageUrl { get; set; }
        public string? VideoUrl { get; set; }

        public string? ButtonText { get; set; }
        public string? LinkUrl { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}