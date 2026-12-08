using AutoMapper;
using GameShelfMini.Services.DTOs.Games;
using GameShelfMini.Web.Models.Games;

namespace GameShelfMini.Web.Mappings
{
    public class GameProfile : Profile
    {
        public GameProfile()
        {
            CreateMap<GamesCreateViewModel, GamesCreateDto>()
                .ReverseMap();

            CreateMap<GamesCreateViewModel, GamesCreateDto>()
               .ReverseMap();

            CreateMap<GamesEditViewModel, GamesEditDto>()
                .ReverseMap();

            CreateMap<GamesDeleteDto, GamesDeleteViewModel>();
        }
    }
}
