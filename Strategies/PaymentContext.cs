using System;

namespace DesignPatternsDemo.Strategies
{
    public class PaymentContext
    {
        private IPaymentStrategy _strategy;

        public PaymentContext(IPaymentStrategy strategy)
        {
            _strategy = strategy ?? throw new ArgumentNullException(nameof(strategy));
        }

        public void SetStrategy(IPaymentStrategy strategy)
        {
            _strategy = strategy ?? throw new ArgumentNullException(nameof(strategy));
            Console.WriteLine($"[PaymentContext] Стратегия оплаты переключена на: {_strategy.Name}");
        }

        public void Pay(decimal amount)
        {
            if (_strategy == null) throw new InvalidOperationException("Стратегия оплаты не задана.");
            _strategy.Pay(amount);
        }
    }
}
