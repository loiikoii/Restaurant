using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurang
{
    internal class Restaurant
    {
        List<MenuItem> Menu = new List<MenuItem>();
        List<MenuItem> OrderId = new List<MenuItem>();
        Queue<Order> Orders = new Queue<Order>();

        

        internal void AddToMenuPre(MenuItem i)
        {
            Menu.Add(i);

        }
        internal void AddToMenu()
        {
            int id = Menu.Count + 1;
            Console.WriteLine($"ID = {id}");
            Console.WriteLine("Vad heter rätten?");
            string name = Console.ReadLine();

            Console.WriteLine("Hur mycket kostar det?");
            if (decimal.TryParse(Console.ReadLine(), out decimal price)) ;
            var newCourse = id + name + price;
            Console.WriteLine($"ID: {id}, {name} - {price}kr");

            Menu.Add(new MenuItem(id, name, price));
            Console.ReadKey();

        }
        internal void ShowMenu()
        {
            foreach (var i in Menu)
            {
                Console.WriteLine(i);
            }
            Console.ReadLine();
            Console.ReadKey();

        }

        internal void CreateOrderPre()
        {
            int choiceId;
            int loop = 0;
            Console.WriteLine("Var sitter ni?");
            if (int.TryParse(Console.ReadLine(), out int tableNumber))
            {

            }
                else
                {
                    loop = 1;
                    //CreateOrder(new Order(OrderId, tableNumber));
                    CreateOrder(new Order(new List<MenuItem>(OrderId), tableNumber));
                    OrderId.Clear();

                }

            while (loop == 0)
            {
                Console.WriteLine("Vad är du sugen på?");
                foreach (var i in Menu)
                {
                    Console.WriteLine($"{i.Id}, {i.Name}");
                }
                Console.WriteLine();
                Console.WriteLine("Skriv in id:");

                if (int.TryParse(Console.ReadLine(), out int choice))
                {

                    if (choice > 0 && choice <= Menu.Count)
                    {
                        choiceId = choice;
                        Console.WriteLine($"{Menu[choice - 1].Name} har lagts till");
                        OrderId.Add(Menu[choice - 1]);
                    }
                }
                    else
                    {
                    if (OrderId.Count != 0)
                    {
                        loop = 1;
                        //CreateOrder(new Order(OrderId, tableNumber));
                        CreateOrder(new Order(new List<MenuItem>(OrderId), tableNumber));
                        OrderId.Clear();
                    }
                    else
                    {
                        Console.WriteLine("Fel input");
                        loop = 1;
                    }
                    }
            }
        }

        internal void CreateOrder(Order order)
        {
            Orders.Enqueue(order);
            Console.ReadKey();

        }
        internal void HandleOrder()
        {
            if (Orders.Count == 0)
            {
                Console.WriteLine("Du har inget i kön");
            }
            else
            {

                Console.WriteLine($"{Orders.Dequeue()}");
            }
            Console.ReadKey();

        }

        internal void ShowOrders()
        {
            if (Orders.Count == 0)
            {
                Console.WriteLine("Inga Beställningar just nu");
            }
            else
            {
                foreach (Order order in Orders)
                order.OrderList();
                
            }
            Console.ReadKey();

        }
        internal void ShowNextOrder()
        {
            if (Orders.Count == 0)
            {
                Console.WriteLine("Du har inget i kön");
            }
            else
            {
                Console.WriteLine(Orders.Peek());
            }
            Console.ReadKey();
        }
        //internal void 
    }

}

