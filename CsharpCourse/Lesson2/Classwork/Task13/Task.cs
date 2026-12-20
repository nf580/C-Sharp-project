namespace CsharpCourse.Lesson2.Classwork.Task13;

public class Task
{
    public void Main()
    {
        //Задание 13
        //Калькулятор доставки
        Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~Пиццерия у дома~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
        //Получение данных
        Console.WriteLine("Введите название товара: ");
        string name = Console.ReadLine();
        Console.WriteLine("Введите стоимость товара (в рублях): ");
        double price = double.Parse(Console.ReadLine());
        Console.WriteLine("Введите вес товара (в килограммах): ");
        double weight = double.Parse(Console.ReadLine());
        Console.WriteLine("Введите расстояние доставки (в метрах): ");
        double distance = double.Parse(Console.ReadLine());
        Console.WriteLine("Введите способ доставки: 1 - Обычная, 2 - Экспресс, 3 - Самовывоз");
        int deliverytype = int.Parse(Console.ReadLine());
        int priceWeight = 0;
        string tip = "Обычная";
        //Обработка данных
        //Проверка ввода



        if (deliverytype > 3 && deliverytype < 1)
        {
            Console.WriteLine("Ошибка, вводите либо 1, либо 2, либо 3");
            return;
        }
        if (weight <= 1)
        {
            priceWeight = 100;
        }
        else if (weight <= 5)
        {
            priceWeight = 200;
        }
        else if (weight <= 10)
        {
            priceWeight = 350;
        }
        else if (weight > 10)
        {
            priceWeight = 500;
        }
        else if (price > 5000)
        {
            priceWeight = 0;
        }
        else if (weight <= 0)
        {
            Console.WriteLine("Ошибка, вес не может быть отрицательным");
        }

        //Стоимость
        switch (deliverytype)
        {
            case 1:
                tip = "Обычная";
                break;
            case 2:
                priceWeight *= 2;
                tip = "Экспресс";
                break;
            case 3:
                priceWeight = 0;
                tip = "Самовывоз";
                break;
        }

        //Вывод данных
        Console.WriteLine("Товар: " + name);
        Console.WriteLine("Стоимость товара: " + price + " рублей");
        Console.WriteLine("Вес: " + weight + "кг");
        Console.WriteLine("Расстояние: " + distance + "м");
        Console.WriteLine("Способ доставки: " + tip);
        Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
        Console.WriteLine("Стоимость доставки: " + priceWeight);
        Console.WriteLine("Итоговая стоимость: " + (price + priceWeight));
    }
}
