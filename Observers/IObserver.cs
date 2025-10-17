using System.Collections.Generic;

namespace DesignPatternsDemo.Observers
{
    public interface IObserver
    {
        void Update(Dictionary<string, decimal> rates);
        string Name { get; }
    }
}
