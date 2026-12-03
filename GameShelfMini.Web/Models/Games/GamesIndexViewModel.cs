using GameShelfMini.Services.DTOs.Games;

namespace GameShelfMini.Web.Models.Games
{
    public class GamesIndexViewModel
    {
        public IReadOnlyList<GamesIndexDto> Games { get; set; } = new List<GamesIndexDto>();
    }
}
