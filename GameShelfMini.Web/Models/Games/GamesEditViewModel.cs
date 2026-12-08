using GameShelfMini.Data.Enums;
using GameShelfMini.Web.Validation;
using System.ComponentModel.DataAnnotations;

namespace GameShelfMini.Web.Models.Games
{
    public class GamesEditViewModel
    {
        public Guid GameId { get; set; }

        [Required(ErrorMessage = "Заглавието е задължително.")]
        [StringLength(200, MinimumLength = 2,
            ErrorMessage = "Заглавието трябва да е между {2} и {1} символа.")]
        [Display(Name = "Заглавие")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Разработчикът е задължителен.")]
        [StringLength(100, MinimumLength = 2,
            ErrorMessage = "Разработчикът трябва да е между {2} и {1} символа.")]
        [Display(Name = "Разработчик")]
        public string DeveloperName { get; set; } = string.Empty;

        [Display(Name = "Платформа")]
        public Platform Platform { get; set; }

        [Display(Name = "Жанр")]
        public Genre Genre { get; set; }

        [ReleaseYear(1970)]
        [Display(Name = "Година на излизане")]
        public int ReleaseYear { get; set; }
    }
}
