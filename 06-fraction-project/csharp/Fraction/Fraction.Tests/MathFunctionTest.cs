namespace Fraction.Tests;

[TestClass]
public class MathFunctionTest
{
    [TestMethod]
    public void GreatestCommonDenominatorTest()
    {
        Assert.AreEqual(2, MathFunctions.GreatestCommonDenominator(4, 6));
        Assert.AreEqual(1, MathFunctions.GreatestCommonDenominator(5, 7));
        Assert.AreEqual(3, MathFunctions.GreatestCommonDenominator(9, 12));
        Assert.AreEqual(6, MathFunctions.GreatestCommonDenominator(18, 24));
        Assert.AreEqual(10, MathFunctions.GreatestCommonDenominator(100, 110));
    }

    [TestMethod]
    public void LeastCommonMultipleTest()
    {
        Assert.AreEqual(12, MathFunctions.LeastCommonMultiple(4, 6));
        Assert.AreEqual(10, MathFunctions.LeastCommonMultiple(5, 10));
        Assert.AreEqual(21, MathFunctions.LeastCommonMultiple(7, 3));
        Assert.AreEqual(36, MathFunctions.LeastCommonMultiple(12, 18));
    }

    [TestMethod]
    public void SimplifyFractionTest()
    {
        var result1 = MathFunctions.SimplifyFraction(2, 4);
        Assert.AreEqual((1, 2), result1);

        var result2 = MathFunctions.SimplifyFraction(6, 9);
        Assert.AreEqual((2, 3), result2);
        
        var result3 = MathFunctions.SimplifyFraction(10, 5);
        Assert.AreEqual((2, 1), result3);
        
        var result4 = MathFunctions.SimplifyFraction(-6, 9);
        Assert.AreEqual((-2, 3), result4);
        
        var result5 = MathFunctions.SimplifyFraction(6, -9);
        Assert.AreEqual((-2, 3), result5);

        var result6 = MathFunctions.SimplifyFraction(-6, -9);
        Assert.AreEqual((2, 3), result6);
    }
}
