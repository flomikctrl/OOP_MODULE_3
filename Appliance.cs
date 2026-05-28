using System;

namespace OOP_Module3
{
    public class Appliance
    {
        public string Category { get; set; }
        public string Country { get; set; }
        public double Price { get; set; }

        public Appliance(string category, string country, double price)
        {
            Category = category;
            Country = country;
            Price = price;
        }
    }

    public static class ApplianceAnalyzer
    {
        public static string CalculateDiscount(Appliance appliance)
        {
            switch (appliance)
            {
                case null:
                    return "Продукт задан некорректно";
                
                case Appliance a when a.Category == "Ноутбук" && a.Country == "Китай":
                    return "Скидка 15%";
                    
                case Appliance a when a.Category == "Ноутбук":
                    return "Скидка 10%";
                    
                case Appliance a when a.Category == "Планшет":
                    double oldPrice = a.Price;
                    double newPrice = oldPrice * 0.95;
                    return $"Планшет. Цена до скидки: {oldPrice}, Цена после: {newPrice} (Скидка 5%)";
                    
                default:
                    return "Скидки нет";
            }
        }
    }
}