using System;

namespace DesignPatternsDemo.Strategies
{
    public class CardPaymentStrategy : IPaymentStrategy
    {
        private readonly string _cardNumber;
        private readonly string _cardHolder;
        private readonly string _expiry;

        public string Name => "Bank Card";

        public CardPaymentStrategy(string cardNumber, string cardHolder, string expiry)
        {
            _cardNumber = cardNumber;
            _cardHolder = cardHolder;
            _expiry = expiry;
        }

        public void Pay(decimal amount)
        {
            // имитация валидации и выполнения транзакции
            Console.WriteLine($"[Card] Платеж {_cardHolder} по карте ****{Last4(_cardNumber)} на сумму {amount:C} выполнен.");
        }

        private string Last4(string card)
        {
            if (string.IsNullOrEmpty(card) || card.Length < 4) return card;
            return card.Substring(card.Length - 4);
        }
    }
}
