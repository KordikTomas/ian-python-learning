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
}
