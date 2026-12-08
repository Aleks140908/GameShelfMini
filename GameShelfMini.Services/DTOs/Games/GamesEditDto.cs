using GameShelfMini.Data.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameShelfMini.Services.DTOs.Games
{
    public class GamesEditDto
    {
        public Guid GameId { get; set; }

        public string Title { get; set; } = string.Empty;

        public string DeveloperName { get; set; } = string.Empty;

        public Platform Platform { get; set; }

        public Genre Genre { get; set; }

        public int ReleaseYear { get; set; }
    }
}
