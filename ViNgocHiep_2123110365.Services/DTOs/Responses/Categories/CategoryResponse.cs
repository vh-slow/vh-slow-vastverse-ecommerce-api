namespace ViNgocHiep_2123110365.Services.DTOs.Responses.Categories
{
    public class CategoryResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string? Image { get; set; }
        public int? ParentId { get; set; }
        public string? ParentName { get; set; }
        public DateTime CreatedAt { get; set; }

        public List<CategoryResponse> SubCategories { get; set; } = new List<CategoryResponse>();
    }
}