namespace LAB09
{
    public class Beans : Product, IDiscountable
    {
        public string BeanType { get; set; }
        public bool Organic { get; set; }
        public Beans(string name, double pricePerKg, double quantityKg, bool isVegetarian, string beanType, bool organic)
            : base(name, pricePerKg, quantityKg, isVegetarian)
        {
            BeanType = beanType;
            Organic = organic;
        }
        public double GetDiscount()
        {
            if (Organic)
            {
                if (QuantityKg >= 3) return 10;
                if (QuantityKg < 3) return 5;
                return 0;
            }
            else
            {
                if (QuantityKg >= 3) return 15;
                if (QuantityKg < 3) return 10;
                return 0;
            }
        }
        public override string ToString()
        {
            return $"[Бобовые] {base.ToString()}, Тип: {BeanType}, Органические: {Organic}";
        }
    }
}
