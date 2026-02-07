using System;
using System.Collections.Generic;
using System.Linq;

namespace OnlineStore
{
    // Класс товара 
    public class Product
    {
        public string Name { get; set; } = "";
        public double Price { get; set; }
    }

    // 1. Интерфейсы и реализации стратегии скидок
    public interface IDiscountStrategy
    {
        double ApplyDiscount(double totalAmount);
    }

    public class NoDiscountStrategy : IDiscountStrategy
    {
        public double ApplyDiscount(double totalAmount) => totalAmount;
    }

    public class PercentageDiscountStrategy : IDiscountStrategy
    {
        private readonly double _percentage;
        public PercentageDiscountStrategy(double percentage)
        {
            _percentage = percentage;
        }
        public double ApplyDiscount(double totalAmount) => totalAmount * (1 - _percentage / 100);
    }

    public class FixedAmountDiscountStrategy : IDiscountStrategy
    {
        private readonly double _amount;
        public FixedAmountDiscountStrategy(double amount)
        {
            _amount = amount;
        }
        public double ApplyDiscount(double totalAmount) => Math.Max(0, totalAmount - _amount);
    }

    public class DiscountCalculator
    {
        private readonly IDiscountStrategy _strategy;

        public DiscountCalculator(IDiscountStrategy strategy)
        {
            _strategy = strategy;
        }

        public double Calculate(double amount)
        {
            return _strategy.ApplyDiscount(amount);
        }
    }

    // 2. Интерфейсы и реализации оплаты 
    public interface IPayment
    {
        void ProcessPayment(double amount);
    }

    public class CreditCardPayment : IPayment
    {
        public void ProcessPayment(double amount)
        {
            Console.WriteLine($"Processing credit card payment of ${amount}");
        }
    }

    public class PayPalPayment : IPayment
    {
        public void ProcessPayment(double amount)
        {
            Console.WriteLine($"Processing PayPal payment of ${amount}");
        }
    }

    public class BankTransferPayment : IPayment
    {
        public void ProcessPayment(double amount)
        {
            Console.WriteLine($"Processing bank transfer of ${amount}");
        }
    }

    // 3. Интерфейсы и реализации доставки 
    public interface IDelivery
    {
        void DeliverOrder(Order order);
    }

    public class CourierDelivery : IDelivery
    {
        public void DeliverOrder(Order order)
        {
            Console.WriteLine($"Delivering order #{order.Id} via Courier.");
        }
    }

    public class PostDelivery : IDelivery
    {
        public void DeliverOrder(Order order)
        {
            Console.WriteLine($"Delivering order #{order.Id} via Post.");
        }
    }

    public class PickUpPointDelivery : IDelivery
    {
        public void DeliverOrder(Order order)
        {
            Console.WriteLine($"Order #{order.Id} is ready at Pick-up Point.");
        }
    }

    // 4. Интерфейсы и реализации уведомлений 
    public interface INotification
    {
        void SendNotification(string message);
    }

    public class EmailNotification : INotification
    {
        public void SendNotification(string message)
        {
            Console.WriteLine($"Email sent: {message}");
        }
    }

    public class SmsNotification : INotification
    {
        public void SendNotification(string message)
        {
            Console.WriteLine($"SMS sent: {message}");
        }
    }

    // Класс Заказа 
    public class Order
    {
        public int Id { get; private set; }
        private List<Product> _products = new List<Product>();
        private string _status;
        private readonly List<INotification> _observers = new List<INotification>();

        public Order(int id)
        {
            Id = id;
            _status = "Created";
        }

        public void AddProduct(Product product)
        {
            _products.Add(product);
        }

        public double CalculateTotal(DiscountCalculator discountCalculator)
        {
            double subTotal = _products.Sum(p => p.Price);
            return discountCalculator.Calculate(subTotal);
        }

        // Подписка на уведомления
        public void Subscribe(INotification notification)
        {
            _observers.Add(notification);
        }

        // Изменение статуса и уведомление
        public void SetStatus(string newStatus)
        {
            _status = newStatus;
            NotifyObservers($"Order #{Id} status changed to: {_status}");
        }

        private void NotifyObservers(string message)
        {
            foreach (var observer in _observers)
            {
                observer.SendNotification(message);
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // 6. Пример использования

            // Создаем заказ
            Order myOrder = new Order(101);

            // Добавляем товары
            myOrder.AddProduct(new Product { Name = "Laptop", Price = 1000 });
            myOrder.AddProduct(new Product { Name = "Mouse", Price = 50 });

            // Настраиваем уведомления
            myOrder.Subscribe(new EmailNotification());
            myOrder.Subscribe(new SmsNotification());

            // Выбираем стратегию скидок и считаем цену
            var discountCalc = new DiscountCalculator(new PercentageDiscountStrategy(10)); 
            double finalPrice = myOrder.CalculateTotal(discountCalc);
            Console.WriteLine($"Total Price after discount: ${finalPrice}");

            // Оплата
            IPayment paymentMethod = new CreditCardPayment();
            paymentMethod.ProcessPayment(finalPrice);

            // Изменяем статус
            myOrder.SetStatus("Paid");

            // Доставка
            IDelivery deliveryMethod = new CourierDelivery();
            deliveryMethod.DeliverOrder(myOrder);

            myOrder.SetStatus("Shipped");

            Console.ReadKey();
        }
    }
}