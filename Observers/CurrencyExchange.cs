using System;
using System.Collections.Generic;
using System.Linq;

namespace DesignPatternsDemo.Observers
{
    public class CurrencyExchange : ISubject
    {
        private readonly List<IObserver> _observers = new();
        private readonly Dictionary<string, decimal> _rates = new(StringComparer.OrdinalIgnoreCase);

        public void SetRate(string currency, decimal rate)
        {
            if (string.IsNullOrWhiteSpace(currency)) throw new ArgumentException("Currency required", nameof(currency));
            _rates[currency.ToUpperInvariant()] = rate;
            Console.WriteLine($"\n[CurrencyExchange] Курс {currency.ToUpperInvariant()} обновлён: {rate}");
            NotifyObservers();
        }

        public Dictionary<string, decimal> GetRates()
        {
            return new Dictionary<string, decimal>(_rates, StringComparer.OrdinalIgnoreCase);
        }

        public void RegisterObserver(IObserver observer)
        {
            if (observer == null) return;
            if (!_observers.Contains(observer))
            {
                _observers.Add(observer);
                Console.WriteLine($"[CurrencyExchange] Добавлен наблюдатель: {observer.Name}");
            }
        }

        public void RemoveObserver(IObserver observer)
        {
            if (observer == null) return;
            if (_observers.Remove(observer))
            {
                Console.WriteLine($"[CurrencyExchange] Удалён наблюдатель: {observer.Name}");
            }
        }

        public void NotifyObservers()
        {
            var snapshot = GetRates();
            Console.WriteLine("[CurrencyExchange] Уведомление наблюдателей...");
            foreach (var obs in _observers.ToList())
            {
                try
                {
                    obs.Update(snapshot);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[CurrencyExchange] Ошибка при уведомлении {obs.Name}: {ex.Message}");
                }
            }
        }
    }
}
