using AutoMapper;
using GameShelfMini.Services.DTOs.Games;
using GameShelfMini.Services.Contracts;
using GameShelfMini.Web.Models.Games;
using Microsoft.AspNetCore.Mvc;

namespace GameShelfMini.Web.Controllers
{
    public class GamesController : Controller
    {
        private readonly IGameService gameService;
        private readonly IMapper mapper;

        public GamesController(IGameService gameService, IMapper mapper)
        {
            this.gameService = gameService;
            this.mapper = mapper;
        }
        public async Task<IActionResult> Index()
        {
            var vm = new GamesIndexViewModel
            {
                Games = await gameService.GetAll()
            };

            return View(vm);
        }

        public IActionResult Create()
        {
            var vm = new GamesCreateViewModel();
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Create(GamesCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (await gameService.ExistsByTitleAndPlatform(model.Title, model.Platform))
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Игра с това заглавие за тази платформа вече съществува.");
                return View(model);
            }

            var gameDto = mapper.Map<GamesCreateDto>(model);

            await gameService.Create(gameDto);

            return RedirectToAction(nameof(Index));
        }
    }
}
