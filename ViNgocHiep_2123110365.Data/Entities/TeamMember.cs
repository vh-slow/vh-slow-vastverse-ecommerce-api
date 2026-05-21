namespace ViNgocHiep_2123110365.Data.Entities
{
    public class TeamMember
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Position { get; set; } = string.Empty;

        public string? AvatarUrl { get; set; }

        public string? Bio { get; set; }

        public int DisplayOrder { get; set; } = 0;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
    }
}