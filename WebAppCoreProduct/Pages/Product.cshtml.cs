using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebAppCoreProduct.Model;

namespace WebAppCoreProduct.Pages
{
    public class ProductModel : PageModel
    {
        //public string Name { get; set; }
        //public decimal? Price { get; set; }
        //public bool IsCorrect { get; set; } = true;
        //public void OnGet(string name, decimal? price)
        //{
        //    if (price == null || price < 0 || string.IsNullOrEmpty(name))
        //    {
        //        IsCorrect = false;
        //        return;
        //    }
        //    Price = price;
        //    Name = name;
        //}
        public bool IsCorrect { get; set; } = true;
        public Product Product { get; set; }
        public string? MessageRezult { get; private set; }
        //public void OnGet(string name, decimal? price)
        //{
        //    Product = new Product();
        //    if (price == null || price < 0 || string.IsNullOrEmpty(name))
        //    {
        //        IsCorrect = false;
        //        return;
        //    }
        //    Product.Price = price;
        //    Product.Name = name;
        //    var result = price * (decimal?)0.18;
        //    MessageRezult = $"Для товара {name} с ценой {price} скидка получится { result}";
        //}

        public void OnGet()
        {
            MessageRezult = "Для товара можно определить скидку";
        }

        public void OnPost(string name, decimal? price)
        {
            Product = new Product();
            if (price == null || price < 0 || string.IsNullOrEmpty(name))
            {
                MessageRezult = "Переданы некорректные данные. Повторите ввод";
                return;
            }
            var result = price * (decimal?)0.18;
            MessageRezult = $"Для товара {name} с ценой {price} скидка получится {result}";
            Product.Price = price;
            Product.Name = name;
        }

        public void OnPostDiscont(string name, decimal? price, double discont)
        {
            Product = new Product();
            var result = price * (decimal?)discont / 100;
            MessageRezult = $"Для товара {name} с ценой {price} и скидкой {discont} получится { result}";
            Product.Price = price;
            Product.Name = name;
        }

        public void OnPostBonus(string name, decimal price, int bonus)
        {
            Product = new Product();
            var result = Math.Abs(price - bonus);  
            MessageRezult = $"Для товара {name} с ценой {price} и использованием  {bonus} бонусов получится {result}";
            Product.Price = price;
            Product.Name = name;
        }
    }
}
