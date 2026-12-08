namespace ValidationCheck
{
    // Власний інтерфейс з завдання (рівно в такому вигляді).
    // where T : IMyNumber<T> гарантує, що дроби додаються лише з дробами,
    // а комплексні - лише з комплексними.
    interface IMyNumber<T> where T : IMyNumber<T>
    {
        T Add(T b);
        T Subtract(T b);
        T Multiply(T b);
        T Divide(T b);
    }
}
