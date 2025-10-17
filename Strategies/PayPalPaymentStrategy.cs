using System;

namespace DesignPatternsDemo.Strategies
{
    public class PayPalPaymentStrategy : IPaymentStrategy
    {
        private readonly string _email;
        public string Name => "PayPal";

        public PayPalPaymentStrategy(string email)
        {
            _email = email;
        }

        public void Pay(decimal amount)
        {
            // имитация вызова PayPal API
            Console.WriteLine($"[PayPal] От {_email} отправлен платеж на {amount:C} через PayPal.");
        }
    }
}
