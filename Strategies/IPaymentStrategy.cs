namespace DesignPatternsDemo.Strategies
{
    public interface IPaymentStrategy
    {
        void Pay(decimal amount);
        string Name { get; }
    }
}
