using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GDShrapt.Reader.Tests
{
    [TestClass]
    public class MemberChainRegressionTests
    {
        [TestMethod]
        [DataRow("\n", false)]
        [DataRow("\r\n", false)]
        [DataRow("\n", true)]
        [DataRow("\r\n", true)]
        public void ParenthesizedChainKeepsReceiverAndArgument(string newline, bool nested)
        {
            var middle = nested ? "\t\t. stages\n" : "";
            var code = ("func f(x):\n\t(\n\t\tx\n" + middle +
                "\t\t. append(make(7))\n\t)\n\treturn x\n").Replace("\n", newline);
            var tree = new GDScriptReader().ParseFileContent(code);
            Assert.AreEqual(code, tree.ToOriginalString());
            Assert.IsFalse(tree.AllInvalidTokens.Any());
            var group = tree.AllNodes.OfType<GDBracketExpression>().Single();
            Assert.IsNotNull(group.CloseBracket);
            var call = (GDCallExpression)group.InnerExpression;
            var member = (GDMemberOperatorExpression)call.CallerExpression;
            Assert.AreEqual("append", member.Identifier.Sequence);
            var receiver = member.CallerExpression;
            if (nested)
            {
                var property = (GDMemberOperatorExpression)receiver;
                Assert.AreEqual("stages", property.Identifier.Sequence);
                receiver = property.CallerExpression;
            }
            Assert.AreEqual("x", ((GDIdentifierExpression)receiver).Identifier.Sequence);
            Assert.AreEqual("make(7)", call.Parameters.OfType<GDCallExpression>().Single().ToString());
            Assert.AreEqual("return x", tree.AllNodes.OfType<GDReturnExpression>().Single().ToString());
        }
    }
}
