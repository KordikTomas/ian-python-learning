using System.Numerics;

namespace Fraction;

public static class MathFunctions
{
    public static T GreatestCommonDenominator<T>(T a, T b) 
        where T : IBinaryInteger<T>
    {
        if (b > a)
        {
            (a, b) = (b, a);
        }

        while (b != T.Zero)
        {
            T remainder = a % b;
            a = b;
            b = remainder;
        }

        return a;
    }

    public static T LeastCommonMultiple<T>(T a, T b)
        where T : IBinaryInteger<T>
    {
        if (a == T.Zero || b == T.Zero)
        {
            return T.Zero;
        }
        return a * b / GreatestCommonDenominator(a, b);
    }

    public static (T, T) SimplifyFraction<T>(T numerator, T denominator)
        where T : IBinaryInteger<T>
    {
        if (denominator == T.Zero)
        {
            throw new DivideByZeroException("Denominator cannot be zero.");
        }
        T gcd = GreatestCommonDenominator(numerator, denominator);
        numerator /= gcd;
        denominator /= gcd;

        if (numerator < T.Zero && denominator < T.Zero)
        {
            numerator = -numerator;
            denominator = -denominator;
        }
        else if (denominator < T.Zero)
        {
            numerator = -numerator;
            denominator = -denominator;
        }

        return (numerator, denominator);
    }
}
