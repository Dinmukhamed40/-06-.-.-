using System;
using DesignPatternsDemo.Strategies;
using DesignPatternsDemo.Observers;

namespace DesignPatternsDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Strategy: Демонстрация оплаты ===");
            // создаём разные стратегии
            var card = new CardPaymentStrategy("1234567812345678", "Ivan Ivanov", "12/27");
            var paypal = new PayPalPaymentStrategy("ivan@example.com");
            var crypto = new CryptoPaymentStrategy("0xABCDEF1234567890");

            // контекст с начальной стратегией — карта
            var paymentContext = new PaymentContext(card);
            paymentContext.Pay(1500.50m);

            // переключаем стратегию на PayPal
            paymentContext.SetStrategy(paypal);
            paymentContext.Pay(49.99m);

            // переключаем стратегию на крипту
            paymentContext.SetStrategy(crypto);
            paymentContext.Pay(0.015m); // сумма в некой валюте (демо)

            // пример: выбор стратегии по пользовательскому вводу
            Console.WriteLine("\n=== Пример выбора стратегии по входу пользователя ===");
            Console.Write("Введите метод оплаты (card/paypal/crypto): ");
            var userChoice = Console.ReadLine()?.Trim().ToLower() ?? "card";

            switch (userChoice)
            {
                case "card":
                    paymentContext.SetStrategy(card);
                    break;
                case "paypal":
                    paymentContext.SetStrategy(paypal);
                    break;
                case "crypto":
                    paymentContext.SetStrategy(crypto);
                    break;
                default:
                    Console.WriteLine("Неизвестный метод оплаты. Используется карта.");
                    paymentContext.SetStrategy(card);
                    break;
            }
            paymentContext.Pay(299.99m);

            // ---------------------------
            // Observer: демонстрация
            // ---------------------------
            Console.WriteLine("\n=== Observer: Демонстрация уведомлений курсов ===");
            var exchange = new CurrencyExchange();

            var logger = new LoggerObserver();
            var alertUsd = new AlertObserver("USD", lowerThreshold: 420, upperThreshold: 480);
            var traderUsd = new SimpleTraderObserver("USD");

            exchange.RegisterObserver(logger);
            exchange.RegisterObserver(alertUsd);
            exchange.RegisterObserver(traderUsd);

            // задаём начальные курсы
            exchange.SetRate("USD", 470.5m);
            exchange.SetRate("EUR", 510.2m);

            // меняем курс USD — все подписчики получат уведомление
            exchange.SetRate("USD", 485.0m);

            // удаляем наблюдателя (например, трейдера)
            exchange.RemoveObserver(traderUsd);

            // ещё одно изменение
            exchange.SetRate("USD", 415.3m);

            Console.WriteLine("\n=== Конец демонстрации ===");
            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}
