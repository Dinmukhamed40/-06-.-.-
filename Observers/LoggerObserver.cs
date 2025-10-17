using System;
using System.Collections.Generic;

namespace DesignPatternsDemo.Observers
{
    public class LoggerObserver : IObserver
    {
        public string Name => "LoggerObserver";

        public void Update(Dictionary<string, decimal> rates)
        {
            Console.WriteLine($"[{Name}] Получены новые курсы:");
            foreach (var kv in rates)
            {
                Console.WriteLine($"  {kv.Key}: {kv.Value}");
            }
        }
    }
}
