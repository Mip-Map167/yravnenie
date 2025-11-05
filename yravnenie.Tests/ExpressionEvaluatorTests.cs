using FluentAssertions;
using Xunit;

namespace yravnenie.Tests;

public class ExpressionEvaluatorTests
{
	[Theory]
	[InlineData("x^3 - x - 2", 1.5213797068, 0.0)]
	[InlineData("(x+2)^(1/3) - x", 1.5213797068, 0.0)]
	public void Evaluate_Returns_Value_Close_To_Zero_At_Root(string expr, double root, double x)
	{
		
		double val = ExpressionEvaluator.Evaluate(expr, root);

	
		val.Should().BeApproximately(0, 1e-8);
	}
}


