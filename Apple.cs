namespace LAB09
{
    public class Apple : Product, IDiscountable
    {
        public string Variety { get; set; }
        public string Country { get; set; }
        public Apple(string name, double pricePerKg, double quantityKg, bool isVegetarian, string variety, string country)
            : base(name, pricePerKg, quantityKg, isVegetarian)
        {
            Variety = variety;
            Country = country;
        }
        public double GetDiscount()
        {
            if (QuantityKg >= 3) return 20;
            if (QuantityKg >= 2) return 10;
            return 5; 
        }
        public override string ToString()
        {
            return $"[Яблоки] {base.ToString()}, Сорт: {Variety}, Страна: {Country}";
        }
    }
}