using InternetShop.Models;
using InternetShop.ViewModels;

namespace InternetShop.Services
{
    public class ProductService
    {

        public List<ProductViewModel> GetProductViewModels()
        {
            return new List<ProductViewModel>();
        }

        public HomeViewModel GetHomeViewModel()
        {
            return new HomeViewModel
            {
                WelcomeMessage = "Добро пожаловать в наш специализированный игровой интернет-магазин SOTCOMM",
                FeaturedProducts = GetProductViewModels().Take(3).ToList(),
                TotalProducts = 0,
                SpecialOffer = "При покупке любого товара от 500р идёт целых 3 ПОДАРКА НА ВАШ ВЫБОР"
            };
        }

        public ContactViewModel GetContactViewModel(string? userName = null)
        {
            return new ContactViewModel
            {
                Address = "г. Челябинск, ул. Воровского, 6 (ТРК «Урал» 3 этаж)",
                Phone = "8 (904) 933-99-11",
                Email = "sotcomm174@mail.ru",
                WorkingHours = "с 10-00 до 22-00",
                UserName = userName
            };
        }
    }
}