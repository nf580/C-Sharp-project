namespace CsharpCourse.Lesson10.Classwork.Task1;

public class Task
{
    public void Main()
    {
        //Урок 10, задание 1
        List<string> cart = new List<string>();

        string operation = "";
        string product = "";
        string n = "0";

        while (true)
        {
            Console.WriteLine("Выберите действие с корзиной: 1 - Добавить товар, 2 - Удалить товар, 3 - Найти товар, 4 - Показать корзину, 5 - Выйти");
            int choice = int.Parse(Console.ReadLine());
            switch (choice)
            {
        
                case 1:
                    Console.WriteLine("Введите товар, который нужно добавить");
                    product = Console.ReadLine();
                    n = AddItem(cart,product);
                    Console.WriteLine(n);
                    break;
                case 2:
                    Console.WriteLine("Введите товар, который нужно удалить");
                    product = Console.ReadLine();
                    n = RemoveItem(cart,product);
                    Console.WriteLine(n);
                    break;
                case 3:
                    Console.WriteLine("Введите товар, который нужно найти");
                    product = Console.ReadLine();
                    n = FindItem(cart,product);
                    Console.WriteLine(n);
                    break;
                case 4:
                    PrintCart(cart);
                    break;
                case 5:
                    return;
                default:
                    Console.WriteLine("Ошибка, введите от 1 до 5!");
                    break;

            }
    
        }
        string AddItem(List<string> cart, string item)
        {
            cart.Add(item);
            return $"Тoвар {item} добавлен в корзину";
        }
        string RemoveItem(List<string> cart, string item)
        {
            if (cart.Remove(item))
            {
                return$"Товар {item} удалён из корзины";
            }
            else
            {
                return"Товар не найден в корзине";
            }
        }

        string FindItem(List<string> cart, string item)
        {
            if (cart.Contains(item))
            {
                return$"Товар «{item}» есть в корзине.";
            }
            else
            {
                return$"Товара «{item}» нет в корзине.";
            }
        }
        void PrintCart(List<string> cart)
        {
            Console.WriteLine("======= КОРЗИНА =======");
            Console.WriteLine();

            for (int i = 0; i < cart.Count; i++)
            {

                Console.WriteLine($"{i + 1}. {cart[i]}");
            }

            Console.WriteLine();
            Console.WriteLine($"Количество товаров: {cart.Count}");
            Console.WriteLine();
            Console.WriteLine("=======================");
        }
    }
}
