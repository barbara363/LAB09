using System;
using System.Collections.Generic;
namespace LAB09
{
    public class Cart
    {
        public int MaxAmount { get; set; }
        private List<Product> products; 
        public Cart(int maxAmount)
        {
            MaxAmount = maxAmount;
            products = new List<Product>();
        }
        public void AddToCart(Product p)
        {
            if (p == null)
            {
                Console.WriteLine("Ошибка: Товар не может быть null.");
                return;
            }
            if (products.Count >= MaxAmount)
            {
                Console.WriteLine($"Ошибка: Корзина заполнена (максимум {MaxAmount} товаров).");
                return;
            }
            products.Add(p);
            Console.WriteLine($"Товар '{p.Name}' добавлен в корзину.");
        }
        public void DeleteFromCart(Product p)
        {
            if (products.Remove(p))
                Console.WriteLine($"Товар '{p.Name}' удален из корзины.");
            else
                Console.WriteLine($"Товар '{p.Name}' не найден в корзине.");
        }
        public double CalculateTotalCost()
        {
            double total = 0;
            foreach (var p in products)
            {
                total += p.GetCost();
            }
            return total;
        }
        public double CalculateDiscountedCost()
        {
            double total = 0;
            foreach (var p in products)
            {
                if (p is IDiscountable discountable)
                {
                    double discount = discountable.GetDiscount();
                    total += p.GetCost() * (1 - discount / 100.0);
                }
                else
                {
                    total += p.GetCost();
                }
            }
            return total;
        }
        public double CalculateAvgVegetarianCost()
        {
            double total = 0;
            int count = 0;
            foreach (var p in products)
            {
                if (p.IsVegetarian)
                {
                    total += p.GetCost();
                    count++;
                }
            }
            return count == 0 ? 0 : total / count;
        }
        public static bool operator ==(Cart c1, Cart c2)
        {
            return c1.CalculateDiscountedCost() == c2.CalculateDiscountedCost();
        }
        public static bool operator !=(Cart c1, Cart c2)
        {
            return !(c1 == c2);
        }
        public override bool Equals(object obj)
        {
            if (obj is Cart c)
                return this == c;
            return false;
        }
        public override int GetHashCode()
        {
            return CalculateDiscountedCost().GetHashCode();
        }
        public void PrintCart()
        {
            if (products.Count == 0)
            {
                Console.WriteLine("Корзина пуста.");
                return;
            }
            foreach (var p in products)
            {
                Console.WriteLine(p.ToString());
            }
        }
    }
}