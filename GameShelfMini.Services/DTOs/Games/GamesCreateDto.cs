using GameShelfMini.Data.Enums;

namespace GameShelfMini.Services.DTOs.Games
{
    public class GamesCreateDto
    {
        public string Title { get; set; } = string.Empty;

        public string DeveloperName { get; set; } = string.Empty;

        public Platform Platform { get; set; }

        public Genre Genre { get; set; }

        public int ReleaseYear { get; set; }
    }
}
