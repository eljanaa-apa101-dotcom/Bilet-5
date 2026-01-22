using Microsoft.Build.Framework;

namespace Steak_House.Areas.Admin.ViewModels.CategoryVM
{
    public class ChefsVM
    {
        [Required]
        public int Id { get; set; }
        [Required]
        public bool IsDeleted { get; set; } = false;
        [Required]

        public string Name { get; set; } = string.Empty;
        [Required]

        public string Description { get; set; } = string.Empty;
        [Required]
        public string Image { get; set; } = string.Empty;
    }
}
