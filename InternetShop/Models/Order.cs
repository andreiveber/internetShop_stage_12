using System.ComponentModel.DataAnnotations;

namespace InternetShop.Models
{
    public class Order
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Поле 'Имя клиента' обязательно для заполнения")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Имя должно содержать от 2 до 100 символов")]
        [Display(Name = "Имя клиента")]
        public string CustomerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Поле 'Email' обязательно для заполнения")]
        [EmailAddress(ErrorMessage = "Введите корректный email")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Поле 'Телефон' обязательно для заполнения")]
        [Phone(ErrorMessage = "Введите корректный номер телефона")]
        [Display(Name = "Телефон")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Поле 'Адрес доставки' обязательно для заполнения")]
        [StringLength(200, MinimumLength = 5, ErrorMessage = "Адрес должен содержать от 5 до 200 символов")]
        [Display(Name = "Адрес доставки")]
        public string Address { get; set; } = string.Empty;

        public int ProductId { get; set; }

        [Display(Name = "Товар")]
        public Product? Product { get; set; }

        [Range(1, 100, ErrorMessage = "Количество должно быть от 1 до 100")]
        [Display(Name = "Количество")]
        public int Quantity { get; set; }

        [Display(Name = "Общая сумма")]
        public decimal TotalPrice { get; set; }

        [Display(Name = "Дата заказа")]
        public DateTime OrderDate { get; set; } = DateTime.Now;

        [Display(Name = "Статус заказа")]
        public string Status { get; set; } = "Новый";
    }
}