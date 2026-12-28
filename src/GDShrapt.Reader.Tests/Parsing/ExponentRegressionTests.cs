using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GDShrapt.Reader.Tests
{
    [TestClass]
    public class ExponentRegressionTests
    {
        [TestMethod]
        [DataRow("1e-6", 0.000001)]
        [DataRow("2E+3", 2000.0)]
        [DataRow("5e2", 500.0)]
        [DataRow("1.0e-6", 0.000001)]
        public void ExponentInComparisonIsOneFloat(string literal, double expected)
        {
            var code = $"func f(v):\n\tif v < {literal}:\n\t\treturn\n";
            var tree = new GDScriptReader().ParseFileContent(code);
            Assert.AreEqual(code, tree.ToOriginalString());
            Assert.IsFalse(tree.AllInvalidTokens.Any());
            var number = tree.AllNodes.OfType<GDNumberExpression>().Single().Number;
            Assert.AreEqual(literal, number.ToString());
            Assert.AreEqual(GDNumberType.Double, number.ResolveNumberType());
            Assert.AreEqual(expected, number.ValueDouble);
        }

        [TestMethod]
        public void HexadecimalEIsStillADigit()
        {
            var expression = new GDScriptReader().ParseExpression("0x1e2");
            var number = ((GDNumberExpression)expression).Number;
            Assert.AreEqual(GDNumberType.LongHexadecimal, number.ResolveNumberType());
            Assert.AreEqual(482L, number.ValueInt64);
            Assert.AreEqual("0x1e2", expression.ToString());
        }
    }
}
