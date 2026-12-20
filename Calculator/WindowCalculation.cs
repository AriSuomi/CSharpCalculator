using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Calculator.Core;

namespace Calculator
{
	// Each window submits snapshots of its controls from the UI thread.
	internal sealed class WindowCalculation
	{
		private long version;

		public async Task RunAsync(string expression, List<Variable> variables, bool useComma, Action<ResultDisplay> display)
		{
			long request = ++version;
			if (string.IsNullOrEmpty(expression))
			{
				return;
			}

			ResultDisplay result = await Task.Run(() => ExpressionCalculator.Calculate(expression, variables, useComma));
			if (request == version)
			{
				display(result);
			}
		}

		public void Invalidate()
		{
			version++;
		}
	}
}
