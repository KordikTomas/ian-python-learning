using System.Numerics;
using System.Text;

namespace Fraction;

public class Fraction<T> where T : IBinaryInteger<T>
{
    public Fraction(T numerator, T denominator)
    {
        if (denominator == T.Zero)
        {
            throw new DivideByZeroException("Denominator cannot be zero.");
        }

        var (n, d) = MathFunctions.SimplifyFraction(numerator, denominator);
        Numerator = n;
        Denominator = d;
    }

    public T Numerator { get; private set; }

    public T Denominator { get; private set; }

    public override string ToString()
    {
        var result = new StringBuilder();

        result.Append(Numerator);
        if (Denominator != T.One)
        {
            result.Append('/');
            result.Append(Denominator);
        }

        return result.ToString();
    }

    public string ToMixedNumberString()
    {
        var result = new StringBuilder();

        var wholeNumber = Numerator / Denominator;
        var remainder = Numerator % Denominator;

        if (wholeNumber != T.Zero)
        {
            result.Append(wholeNumber);
            if (remainder != T.Zero)
            {
                result.Append(' ');
                if (remainder < T.Zero)
                {
                    remainder = -remainder;
                }
            }
        }

        if (remainder != T.Zero)
        {
            result.Append(remainder);
            result.Append('/');
            result.Append(Denominator);
        }

        return result.ToString();
    }
}
