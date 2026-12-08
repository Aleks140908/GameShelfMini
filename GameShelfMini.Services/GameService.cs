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
    public class GameService : IGameService
    {
        private readonly GameDbContext db;

        public GameService(GameDbContext context)
        {
            db = context;
        }
        public async Task Create(GamesCreateDto gameDto)
        {
            var dev = await GetOrCreateDeveloper(gameDto.DeveloperName);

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
        public Task<GamesEditDto?> GetForEdit(Guid id)
        {
            return db.Games
                .AsNoTracking()
                .Where(g => g.GameId == id)
                .Select(g => new GamesEditDto
                {
                    GameId = g.GameId,
                    Title = g.Title,
                    DeveloperName = db.Developers
                        .Where(d => d.DeveloperId == g.DeveloperId)
                        .Select(d => d.Name)
                        .FirstOrDefault() ?? string.Empty,
                    Platform = g.Platform,
                    Genre = g.Genre,
                    ReleaseYear = g.ReleaseYear
                })
                .FirstOrDefaultAsync();
        }
        public async Task<bool> Edit(GamesEditDto gameDto)
        {
            var game = await db.Games
                .Include(g => g.GameDevelopers)
                .FirstOrDefaultAsync(g => g.GameId == gameDto.GameId);

            if (game is null)
            {
                return false;
            }

            var dev = await GetOrCreateDeveloper(gameDto.DeveloperName);

            if (game.DeveloperId != dev.DeveloperId)
            { 
                var oldLinks = game.GameDevelopers
                    .Where(gd => gd.DeveloperId == game.DeveloperId)
                    .ToList();
                db.GameDevelopers.RemoveRange(oldLinks);

                game.DeveloperId = dev.DeveloperId;

                if (!game.GameDevelopers.Any(gd => gd.DeveloperId == dev.DeveloperId))
                {
                    game.GameDevelopers.Add(new GameDeveloper
                    {
                        Game = game,
                        Developer = dev
                    });
                }
            }

            game.Title = gameDto.Title.Trim();
            game.Platform = gameDto.Platform;
            game.Genre = gameDto.Genre;
            game.ReleaseYear = gameDto.ReleaseYear;

            await db.SaveChangesAsync();
            return true;
        }
        public Task<GamesDeleteDto?> GetForDelete(Guid id)
        {
            return db.Games
                .AsNoTracking()
                .Where(g => g.GameId == id)
                .Select(g => new GamesDeleteDto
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
                .FirstOrDefaultAsync();
        }

        public async Task<bool> Delete(Guid id)
        {
            var game = await db.Games
                .Include(g => g.GameDevelopers)
                .FirstOrDefaultAsync(g => g.GameId == id);

            if (game is null)
            {
                return false;
            }

            db.Games.Remove(game);
            await db.SaveChangesAsync();
            return true;
        }

        public Task<bool> HasLoans(Guid id)
        {
            return db.Loans.AnyAsync(l => l.GameId == id);
        }


        public async Task<bool> ExistsByTitleAndPlatform(string title, Platform platform, Guid? excludeGameId = null)
        {
            var query = db.Games.Where(g => g.Title == title && g.Platform == platform);

            if (excludeGameId.HasValue)
            {
                query = query.Where(g => g.GameId != excludeGameId.Value);
            }

            return await query.AnyAsync();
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
        private async Task<Developer> GetOrCreateDeveloper(string name)
        {
            var developerName = name.Trim();

            var dev = await db.Developers.FirstOrDefaultAsync(d => d.Name == developerName);

            if (dev is null)
            {
                dev = new Developer { DeveloperId = Guid.NewGuid(), Name = developerName };
                db.Developers.Add(dev);
            }

            return dev;
        }

       
    }
}
