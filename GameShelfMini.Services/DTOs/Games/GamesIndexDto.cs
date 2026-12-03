using GameShelfMini.Data.Enums;

namespace GameShelfMini.Services.DTOs.Games
{
    public class GamesIndexDto
    {
        public Guid GameId { get; set; }
        public string Title { get; set; } = string.Empty;
        public List<string> DeveloperNames { get; set; } = new List<string>();
        public Platform Platform { get; set; }
        public Genre Genre { get; set; }
        public int ReleaseYear { get; set; }
    }
}
