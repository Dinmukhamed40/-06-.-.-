using System;
using System.Collections.Generic;

namespace DesignPatternsDemo.Observers
{
    public class AlertObserver : IObserver
    {
        public string Name => "AlertObserver";
        private readonly string _currency;
        private readonly decimal _upperThreshold;
        private readonly decimal _lowerThreshold;

        public AlertObserver(string currency, decimal lowerThreshold, decimal upperThreshold)
        {
            _currency = currency.ToUpperInvariant();
            _lowerThreshold = lowerThreshold;
            _upperThreshold = upperThreshold;
        }

        public void Update(Dictionary<string, decimal> rates)
        {
            if (rates == null) return;
            if (rates.TryGetValue(_currency, out var value))
            {
                if (value >= _upperThreshold)
                {
                    Console.WriteLine($"[{Name}] ALERT: {_currency} >= {_upperThreshold} (текущий: {value})");
                }
                else if (value <= _lowerThreshold)
                {
                    Console.WriteLine($"[{Name}] ALERT: {_currency} <= {_lowerThreshold} (текущий: {value})");
                }
                else
                {
                    Console.WriteLine($"[{Name}] {_currency} в норме: {value}");
                }
            }
            else
            {
                Console.WriteLine($"[{Name}] Нет данных по {_currency}");
            }
        }
    }
}
