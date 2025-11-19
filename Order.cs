using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Restaurang
{
    internal class Order
    {
        // I denna klass använder vi i stället private fields
        static int orderIdCounter = 1;
        private int _orderId;
        private List<MenuItem> _orderItems;
        private int _tableNumber;

        public Order(List<MenuItem> orderItems, int tableNumber)
        {
            // Automatiskt skapande av id
            _orderId = orderIdCounter;
            orderIdCounter++;
            _orderItems = orderItems;
            _tableNumber = tableNumber;
        }
        internal void OrderList()
        {
            Console.WriteLine($"Order{_orderId}: - - - Bord: {_tableNumber}\n" +
                $"{_orderItems.Count} Antal rätter");
            foreach (var i in _orderItems)
            {
                Console.WriteLine(i);
            }
            Console.WriteLine();
        }
        public override string ToString()
        {
            string itemsText = "";

            foreach (var item in _orderItems)
            {
                itemsText += $" - {item}\n";
            }

            return
                $"Order {_orderId}\n" +
                $"Bord: {_tableNumber}\n" +
                $"Antal rätter: {_orderItems.Count}\n" +
                $"{itemsText}";
        }
    }
}
