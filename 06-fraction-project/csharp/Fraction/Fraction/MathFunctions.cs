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
}
