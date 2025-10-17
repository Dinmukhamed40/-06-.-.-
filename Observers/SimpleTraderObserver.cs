using System;
using System.Collections.Generic;

namespace DesignPatternsDemo.Observers
{
    public class SimpleTraderObserver : IObserver
    {
        public string Name => "SimpleTraderObserver";
        private readonly string _currency;

        public SimpleTraderObserver(string currency)
        {
            _currency = currency.ToUpperInvariant();
        }

        public void Update(Dictionary<string, decimal> rates)
        {
            if (rates == null) return;
            if (rates.TryGetValue(_currency, out var value))
            {
                if (value < 430)
                {
                    Console.WriteLine($"[{Name}] Решение: ПОКУПАТЬ {_currency} при курсе {value}");
                }
                else if (value > 500)
                {
                    Console.WriteLine($"[{Name}] Решение: ПРОДАВАТЬ {_currency} при курсе {value}");
                }
                else
                {
                    Console.WriteLine($"[{Name}] Ждать для {_currency}: {value}");
                }
            }
            else
            {
                Console.WriteLine($"[{Name}] Нет данных по {_currency}");
            }
        }
    }
}
