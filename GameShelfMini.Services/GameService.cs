using GameShelfMini.Data;
using GameShelfMini.Data.Entities;
using GameShelfMini.Data.Enums;
using GameShelfMini.Services.Contracts;
using GameShelfMini.Services.DTOs.Games;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameShelfMini.Services
{
    public class GameService:IGameService
    {
        private readonly GameDbContext db;

        public GameService(GameDbContext context)
        {
            db = context;
        }
        public async Task Create(string title, string developer, Platform platform, Genre genre, int releaseYear)
        {
            var dev = await db.Developers.FirstOrDefaultAsync(d => d.Name == developer);

            if (dev is null)
            {
                dev = new Developer{DeveloperId = Guid.NewGuid(), Name = developer};
                db.Developers.Add(dev);
            }

            var game = new Game
            {
                GameId = Guid.NewGuid(),
                Title = title,
                DeveloperId = dev.DeveloperId,
                Platform = platform,
                Genre = genre,
                ReleaseYear = releaseYear
            };
            game.GameDevelopers.Add(new GameDeveloper
            {
                Game = game,
                Developer = dev
            });

                db.Games.Add(game);
            await db.SaveChangesAsync();
        }

        public Task<List<GamesIndexDto>> GetAll()
        {
            return db.Games
                .OrderBy(g => g.Title)
                .Select(g => new GamesIndexDto
                {
                    GameId = g.GameId,
                    Title = g.Title,
                    DeveloperNames = g.GameDevelopers
                        .Select(gd => gd.Developer.Name)
                        .ToList(),
                    Platform = g.Platform,
                    Genre = g.Genre,
                    ReleaseYear = g.ReleaseYear
                })
                .ToListAsync();
        }
    }
}
