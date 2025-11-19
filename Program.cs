
namespace Restaurang
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MenuItem Röding = new MenuItem(1, "Rödingfilé", 450);
            MenuItem Kummelrygg = new MenuItem(2, "Kummelrygg", 450);
            MenuItem Cote = new MenuItem(3, "Côte de Beuf", 1095); //För 2p
            MenuItem Aubergine = new MenuItem(4, "Aubergine", 300);
            Restaurant r = new Restaurant();
            r.AddToMenuPre(Röding);
            r.AddToMenuPre(Kummelrygg);
            r.AddToMenuPre(Cote);
            r.AddToMenuPre(Aubergine);
            int choice = -1;
            while (choice != 7)
            {
                Console.WriteLine("Välkommen! Välj ett av våra fina alternativ");
                Console.WriteLine("1. Visa meny.\n" +
                    "2. Lägg till i menyn.\n" +
                    "3. Starta beställning. \n" +
                    "4. Spetta beställning.\n" +
                    "5. Visa beställningar.\n" +
                    "6. Visa nästa beställning.\n" +
                    "7. Quit.");
                if(int.TryParse(Console.ReadLine(), out choice))
                {
                    switch (choice)
                    {
                        case 1:
                            r.ShowMenu();
                            Console.Clear();
                            break;
                        case 2:
                            r.AddToMenu();
                            Console.Clear();
                            break;
                        case 3:
                            r.CreateOrderPre();
                            Console.Clear();
                            break;
                        case 4:
                            r.HandleOrder();
                            Console.Clear();
                            break;
                        case 5:
                            r.ShowOrders();
                            Console.Clear();
                            break;
                        case 6:
                            r.ShowNextOrder();
                            Console.Clear();
                            break;
                        case 7:
                            Console.WriteLine("Hejdå!");
                            break;
                    }
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine("Fel input");
                }
            }


        }
    }
}
