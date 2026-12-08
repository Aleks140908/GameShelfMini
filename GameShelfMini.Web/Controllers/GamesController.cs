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
            [HttpGet]
            public async Task<IActionResult> Edit(Guid id)
            {
                var dto = await gameService.GetForEdit(id);

                if (dto is null)
                {
                    return NotFound();
                }

                var vm = mapper.Map<GamesEditViewModel>(dto);
                return View(vm);
            }

            [HttpPost]
            public async Task<IActionResult> Edit(Guid id, GamesEditViewModel model)
            {
                if (id != model.GameId)
                {
                    return BadRequest();
                }

                if (!ModelState.IsValid)
                {
                    return View(model);
                }

                if (await gameService.ExistsByTitleAndPlatform(model.Title, model.Platform, model.GameId))
                {
                    ModelState.AddModelError(
                        string.Empty,
                        "Игра с това заглавие за тази платформа вече съществува.");
                    return View(model);
                }

                var dto = mapper.Map<GamesEditDto>(model);

                if (!await gameService.Edit(dto))
                {
                    return NotFound();
                }

                return RedirectToAction(nameof(Index));
            }

            [HttpGet]
            public async Task<IActionResult> Delete(Guid id)
            {
                var dto = await gameService.GetForDelete(id);

                if (dto is null)
                {
                    return NotFound();
                }

                var vm = mapper.Map<GamesDeleteViewModel>(dto);

                if (await gameService.HasLoans(id))
                {
                    ModelState.AddModelError(
                        string.Empty,
                        "Играта не може да бъде изтрита, защото има записани заеми.");
                }

                return View(vm);
            }

            [HttpPost, ActionName("Delete")]
            public async Task<IActionResult> DeleteConfirmed(Guid id)
            {
                if (await gameService.HasLoans(id))
                {
                    var dto = await gameService.GetForDelete(id);

                    if (dto is null)
                    {
                        return NotFound();
                    }

                    ModelState.AddModelError(
                        string.Empty,
                        "Играта не може да бъде изтрита, защото има записани заеми.");
                    return View(nameof(Delete), mapper.Map<GamesDeleteViewModel>(dto));
                }

                if (!await gameService.Delete(id))
                {
                    return NotFound();
                }

                return RedirectToAction(nameof(Index));
            }
        
    }
}

