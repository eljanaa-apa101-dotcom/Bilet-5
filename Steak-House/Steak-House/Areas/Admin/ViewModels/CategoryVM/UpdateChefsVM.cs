using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Steak_House.Areas.Admin.ViewModels.CategoryVM
{
    public class UpdateChefsVM
    {
        public int ID { get; set; }

        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required")]
        public string Description { get; set; } = string.Empty;

        public IFormFile? Image { get; set; }

        public string? ExistingImage { get; set; }
    }
}
