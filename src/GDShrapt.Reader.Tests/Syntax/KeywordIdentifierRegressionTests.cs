using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GDShrapt.Reader.Tests
{
    [TestClass]
    public class KeywordIdentifierRegressionTests
    {
        [TestMethod]
        [DataRow("mat")]
        [DataRow("ma")]
        [DataRow("matc")]
        [DataRow("ret")]
        [DataRow("material")]
        public void MemberAssignmentKeepsWholeIdentifier(string name)
        {
            var code = $"func f({name}):\n\t{name}.color = Color.RED\n";
            var tree = new GDScriptReader().ParseFileContent(code);
            Assert.AreEqual(code, tree.ToOriginalString());
            Assert.IsFalse(tree.AllInvalidTokens.Any());
            var assignment = tree.AllNodes.OfType<GDDualOperatorExpression>().Single();
            Assert.AreEqual(GDDualOperatorType.Assignment, assignment.OperatorType);
            var left = (GDMemberOperatorExpression)assignment.LeftExpression;
            Assert.AreEqual(name, left.CallerExpression.ToString());
            Assert.AreEqual("color", left.Identifier.Sequence);
            Assert.AreEqual("Color.RED", assignment.RightExpression.ToString());
        }

        [TestMethod]
        public void SplitKeywordStillSuggestsReturn()
        {
            var code = "func f():\n\tret urn 5";
            var tree = new GDScriptReader().ParseFileContent(code);
            Assert.AreEqual(code, tree.ToOriginalString());
            Assert.IsTrue(tree.AllInvalidTokens.Any(t =>
                t.Sequence == "ret" && t.PossibleKeyword == "return"));
        }
    }
}
