using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Steak_House.Areas.Admin.ViewModels.CategoryVM
{
    public class CreateChefsVM
    {
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Image is required")]
        public IFormFile Image { get; set; } = null!;
    }
}
