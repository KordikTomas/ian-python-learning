using System;
using System.Collections.Generic;
using System.Text;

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
}
