using System.ComponentModel.DataAnnotations;

namespace InternetShop.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Название категории обязательно")]
        [StringLength(100, MinimumLength = 2)]
        [Display(Name = "Название категории")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Описание")]
        public string? Description { get; set; }

        [Display(Name = "URL изображения")]
        public string? ImageUrl { get; set; }

        [Required]
        [Display(Name = "URL-ярлык")]
        public string Slug { get; set; } = string.Empty;
        public ICollection<Product>? Products { get; set; }
    }
}