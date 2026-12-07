namespace LAB09
{
    public class Product
    {
        public string Name { get; set; }
        public double PricePerKg { get; set; }
        public double QuantityKg { get; set; }
        public bool IsVegetarian { get; set; }
        public Product(string name, double pricePerKg, double quantityKg, bool isVegetarian)
        {
            Name = name;
            PricePerKg = pricePerKg;
            QuantityKg = quantityKg;
            IsVegetarian = isVegetarian;
        }
        public double GetCost()
        {
            return PricePerKg * QuantityKg;
        }
        public override string ToString()
        {
            return $"{Name} (Вес: {QuantityKg} кг, Цена/кг: {PricePerKg} руб.)";
        }
    }
}
