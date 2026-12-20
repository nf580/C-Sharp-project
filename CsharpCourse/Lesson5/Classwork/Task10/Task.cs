namespace CsharpCourse.Lesson5.Classwork.Task10;

public class Task
{
    public void Main()
    {
        //Задание 10
        bool TryCreateOrder(double balance, double productPrice, int quantity, out double totalPrice, out double remainingBalance)
        {
            if (quantity <= 0)
            {

                totalPrice = 0;
                remainingBalance = balance;
                return false;
            }
            totalPrice = productPrice * quantity;
            if (totalPrice > balance)
            {

                remainingBalance = balance;
                return false;
            }
            else
            {
                remainingBalance = balance - totalPrice;
            }
            return true;

        }
        Console.WriteLine("Введите ваш баланс: ");
        double balance = double.Parse(Console.ReadLine());
        Console.WriteLine("Введите цену товара: ");
        double productPrice = double.Parse(Console.ReadLine());
        Console.WriteLine("Введите кол-во товара: ");
        int quantity = int.Parse(Console.ReadLine());


        if (TryCreateOrder(balance, productPrice, quantity, out double totalPrice, out double remainingBalance))
        {
            Console.WriteLine("========================================");
            Console.WriteLine("Баланс: " + balance);
            Console.WriteLine("Цена товара: " + productPrice);
            Console.WriteLine("Количество: " + quantity);
            Console.WriteLine();
            Console.WriteLine("Заказ создан!");
            Console.WriteLine();
            Console.WriteLine("Стоимость заказа: " + totalPrice);
            Console.WriteLine("Остаток: " + remainingBalance);
            Console.WriteLine("========================================");
        }
        else
        {
            Console.WriteLine("========================================");
            Console.WriteLine("Баланс: " + balance);
            Console.WriteLine("Цена товара: " + productPrice);
            Console.WriteLine("Количество: " + quantity);
            Console.WriteLine();
            Console.WriteLine("Не удалось сделать заказ.");
            Console.WriteLine("Недостаточно средств.");
        }
    }
}
