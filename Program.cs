using System;
namespace LAB09
{
    class Program
    {
        static void Main(string[] args)
        {
            Cart cart1 = new Cart(5);
            Cart cart2 = new Cart(5);

            Meat meat = new Meat("Говядина", 500, 3.5, false, 15, "Говяжье");       
            Beans beans = new Beans("Фасоль", 150, 2.5, true, "Красная", true);    
            Apple apple = new Apple("Яблоки", 120, 4, true, "Голден", "Беларусь");  
            Meat chicken = new Meat("Курица", 300, 1, false, 5, "Птица");          
            Apple apple2 = new Apple("Яблоки", 100, 1, true, "Антоновка", "Беларусь");

            cart1.AddToCart(meat);
            cart1.AddToCart(beans);
            cart1.AddToCart(apple);
            cart1.AddToCart(chicken);
            cart1.AddToCart(apple2);

            Beans extraBeans = new Beans("Горох", 100, 1, true, "Желтый", false);
            cart1.AddToCart(extraBeans); 

            cart1.PrintCart();
            Console.WriteLine($"Общая стоимость (без скидок): {cart1.CalculateTotalCost()} руб.");
            Console.WriteLine($"Общая стоимость (со скидками): {cart1.CalculateDiscountedCost():F2} руб.");
            Console.WriteLine($"Средняя стоимость вегетарианских товаров (без скидок): {cart1.CalculateAvgVegetarianCost():F2} руб.");

            cart1.DeleteFromCart(chicken);
            Console.WriteLine($"Стоимость после удаления курицы (со скидками): {cart1.CalculateDiscountedCost():F2} руб.");

            cart2.AddToCart(new Meat("Говядина", 500, 3.5, false, 15, "Говяжье"));
            cart2.AddToCart(new Beans("Фасоль", 150, 2.5, true, "Красная", true));
            cart2.AddToCart(new Apple("Яблоки", 120, 4, true, "Голден", "Беларусь"));
            cart2.AddToCart(new Apple("Яблоки", 100, 1, true, "Антоновка", "Россия"));

            Console.WriteLine($"Стоимость Корзины 1 (со скидками): {cart1.CalculateDiscountedCost():F2}");
            Console.WriteLine($"Стоимость Корзины 2 (со скидками): {cart2.CalculateDiscountedCost():F2}");

            Console.WriteLine($"Корзина 1 == Корзина 2? {cart1 == cart2}");
            Console.WriteLine($"Корзина 1 != Корзина 2? {cart1 != cart2}");

            Cart emptyCart = new Cart(5);
            Console.WriteLine($"Средняя стоимость вегетарианских (пустая): {emptyCart.CalculateAvgVegetarianCost()} руб.");
            Console.WriteLine($"Общая стоимость со скидками (пустая): {emptyCart.CalculateDiscountedCost()} руб.");
            Console.WriteLine($"Пустая корзина == Корзина 1? {emptyCart == cart1}");

            Console.ReadLine();
        }
    }
}
