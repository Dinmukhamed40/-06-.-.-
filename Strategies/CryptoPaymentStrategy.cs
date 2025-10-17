using System;

namespace DesignPatternsDemo.Strategies
{
    public class CryptoPaymentStrategy : IPaymentStrategy
    {
        private readonly string _walletAddress;
        public string Name => "Cryptocurrency";

        public CryptoPaymentStrategy(string walletAddress)
        {
            _walletAddress = walletAddress;
        }

        public void Pay(decimal amount)
        {
            // имитация транзакции в криптовалюте
            Console.WriteLine($"[Crypto] Транзакция на {amount} отправлена на кошелёк {_walletAddress}. (Подтверждение в сети...)");
        }
    }
}
