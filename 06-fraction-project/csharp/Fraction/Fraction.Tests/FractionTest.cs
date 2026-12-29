namespace Fraction.Tests;

[TestClass]
public class FractionTest
{
    [TestMethod]
    public void FractionCreationTest()
    {
        var fraction1 = new Fraction<int>(2, 4);
        Assert.AreEqual(1, fraction1.Numerator);
        Assert.AreEqual(2, fraction1.Denominator);
        
        var fraction2 = new Fraction<int>(6, -9);
        Assert.AreEqual(-2, fraction2.Numerator);
        Assert.AreEqual(3, fraction2.Denominator);

        var fraction3 = new Fraction<int>(-6, -9);
        Assert.AreEqual(2, fraction3.Numerator);
        Assert.AreEqual(3, fraction3.Denominator);
    }

    [TestMethod]
    public void FractionToStringTest()
    {
        var fraction1 = new Fraction<int>(3, 4);
        Assert.AreEqual("3/4", fraction1.ToString());

        var fraction2 = new Fraction<int>(5, 1);
        Assert.AreEqual("5", fraction2.ToString());

        var fraction3 = new Fraction<int>(-2, 3);
        Assert.AreEqual("-2/3", fraction3.ToString());
    }

    [TestMethod]
    public void FractionToMixedNumberStringTest()
    {
        var fraction1 = new Fraction<int>(7, 4);
        Assert.AreEqual("1 3/4", fraction1.ToMixedNumberString());

        var fraction2 = new Fraction<int>(-7, 4);
        Assert.AreEqual("-1 3/4", fraction2.ToMixedNumberString());
        
        var fraction3 = new Fraction<int>(8, 4);
        Assert.AreEqual("2", fraction3.ToMixedNumberString());

        var fraction4 = new Fraction<int>(1, 2);
        Assert.AreEqual("1/2", fraction4.ToMixedNumberString());

        var fraction5 = new Fraction<int>(-2, 5);
        Assert.AreEqual("-2/5", fraction5.ToMixedNumberString());
    }
}
