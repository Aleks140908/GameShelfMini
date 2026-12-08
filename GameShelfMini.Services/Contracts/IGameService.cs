using GameShelfMini.Data.Enums;
using GameShelfMini.Services.DTOs.Games;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameShelfMini.Services.Contracts
{
    public interface IGameService
    {
        Task<List<GamesIndexDto>> GetAll();
        Task Create(GamesCreateDto gameDto);

        Task<bool> ExistsByTitleAndPlatform(string title, Platform platform, Guid? excludeGameId = null);
        Task<GamesEditDto?> GetForEdit(Guid id);

        Task<bool> Edit(GamesEditDto gameDto);

        Task<GamesDeleteDto?> GetForDelete(Guid id);

        Task<bool> Delete(Guid id);

        Task<bool> HasLoans(Guid id);

        
    }
}
