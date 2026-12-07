namespace LAB09
{
    public class Meat : Product, IDiscountable
    {
        public double FatPercent { get; set; }
        public string MeatType { get; set; }
        public Meat(string name, double pricePerKg, double quantityKg, bool isVegetarian, double fatPercent, string meatType)
            : base(name, pricePerKg, quantityKg, isVegetarian)
        {
            FatPercent = fatPercent;
            MeatType = meatType;
        }
        public double GetDiscount()
        {
            if (QuantityKg >= 3) return 15;
            if (QuantityKg >= 2) return 10;
            return 5;
        }
        public override string ToString()
        {
            return $"[Мясо] {base.ToString()}, Жирность: {FatPercent}%, Тип: {MeatType}";
        }
    }
}