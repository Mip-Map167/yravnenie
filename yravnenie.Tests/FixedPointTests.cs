using FluentAssertions;
using System;
using Xunit;

namespace yravnenie.Tests;

public class FixedPointTests
{
	[Fact]
	public void FixedPoint_Converges_For_Cubic_With_gx_Cuberoot()
	{
		
		string gx = "(x+2)^(1/3)";
		double x = 1.5;
		double eps = 1e-8;
		int guard = 10000;

		
		int k = 0;
		while (k < guard)
		{
			double next = ExpressionEvaluator.Evaluate(gx, x);
			if (double.IsNaN(next) || double.IsInfinity(next))
				throw new Exception("g(x) produced invalid value");
			if (Math.Abs(next - x) < eps) { x = next; break; }
			x = next;
			k++;
		}

		x.Should().BeApproximately(1.5213797068, 1e-6);
	}
}


