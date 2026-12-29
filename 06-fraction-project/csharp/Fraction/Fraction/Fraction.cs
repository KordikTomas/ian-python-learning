using System.Numerics;

namespace Fraction;

public class Fraction<T> where T : IBinaryInteger<T>
{
    public Fraction(T numerator, T denominator)
    {
        var (n, d) = MathFunctions.SimplifyFraction(numerator, denominator);
        Numerator = n;
        Denominator = d;
    }

    public T Numerator { get; private set; }

    public T Denominator { get; private set; }
}
