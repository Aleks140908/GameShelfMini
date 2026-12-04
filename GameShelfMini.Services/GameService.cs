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
        public async Task Create(GamesCreateDto gameDto)
        {
            var developerName = gameDto.DeveloperName.Trim();

            var dev = await db.Developers.FirstOrDefaultAsync(d => d.Name == developerName);

            if (dev is null)
            {
                dev = new Developer { DeveloperId = Guid.NewGuid(), Name = developerName };
                db.Developers.Add(dev);
            }

            var game = new Game
            {
                GameId = Guid.NewGuid(),
                Title = gameDto.Title.Trim(),
                DeveloperId = dev.DeveloperId,
                Platform = gameDto.Platform,
                Genre = gameDto.Genre,
                ReleaseYear = gameDto.ReleaseYear
            };
            game.GameDevelopers.Add(new GameDeveloper
            {
                Game = game,
                Developer = dev
            });

            db.Games.Add(game);
            await db.SaveChangesAsync();
        }

        public Task<bool> ExistsByTitleAndPlatform(string title, Platform platform)
        {
            var normalizedTitle = title.Trim();

            return db.Games.AnyAsync(g => g.Title == normalizedTitle && g.Platform == platform);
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
