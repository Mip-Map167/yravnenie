using System.Globalization;

namespace yravnenie
{
	public static class ExpressionEvaluator
	{
		private enum TokenType
		{
			Number,
			Variable,
			Operator,
			Function,
			LeftParen,
			RightParen,
		}

		private sealed class Token
		{
			public TokenType Type { get; }
			public string Text { get; }
			public double Number { get; }

			public Token(TokenType type, string text)
			{
				Type = type;
				Text = text;
			}

			public Token(double number)
			{
				Type = TokenType.Number;
				Text = number.ToString(CultureInfo.InvariantCulture);
				Number = number;
			}
		}

		private static readonly HashSet<string> Functions = new(StringComparer.OrdinalIgnoreCase)
		{
			"sin","cos","tan","asin","acos","atan",
			"sqrt","abs","ln","log","exp"
		};

		private static readonly Dictionary<string, (int precedence, bool rightAssoc)> Ops = new()
		{
			{"+", (1, false)},
			{"-", (1, false)},
			{"*", (2, false)},
			{"/", (2, false)},
			{"^", (3, true)}
		};

		public static double Evaluate(string expression, double x)
		{
			if (string.IsNullOrWhiteSpace(expression))
				throw new ArgumentException("Выражение пустое");

			var tokens = Tokenize(expression);
			var rpn = ToRpn(tokens);
			return EvalRpn(rpn, x);
		}

		private static List<Token> Tokenize(string expr)
		{
		
			expr = expr.Replace(',', '.');
			var tokens = new List<Token>();
			int i = 0;
			while (i < expr.Length)
			{
				char c = expr[i];
				if (char.IsWhiteSpace(c)) { i++; continue; }

				if (char.IsDigit(c) || (c == '.' && i + 1 < expr.Length && char.IsDigit(expr[i + 1])))
				{
					int start = i;
					i++;
					while (i < expr.Length && (char.IsDigit(expr[i]) || expr[i] == '.')) i++;
					var numStr = expr.Substring(start, i - start);
					if (!double.TryParse(numStr, NumberStyles.Float, CultureInfo.InvariantCulture, out double val))
						throw new FormatException($"Неверное число: {numStr}");
					tokens.Add(new Token(val));
					continue;
				}

				if (char.IsLetter(c))
				{
					int start = i;
					i++;
					while (i < expr.Length && (char.IsLetter(expr[i]) || char.IsDigit(expr[i]) || expr[i]=='_')) i++;
					var name = expr.Substring(start, i - start);
					if (string.Equals(name, "x", StringComparison.OrdinalIgnoreCase))
					{
						tokens.Add(new Token(TokenType.Variable, name));
					}
					else if (Functions.Contains(name))
					{
						tokens.Add(new Token(TokenType.Function, name));
					}
					else
					{
						throw new FormatException($"Неизвестный идентификатор: {name}");
					}
					continue;
				}

				if (c == '(')
				{
					tokens.Add(new Token(TokenType.LeftParen, "("));
					i++;
					continue;
				}
				if (c == ')')
				{
					tokens.Add(new Token(TokenType.RightParen, ")"));
					i++;
					continue;
				}

			
				if ((c == '+' || c == '-') && (tokens.Count == 0 || tokens[^1].Type == TokenType.Operator || tokens[^1].Type == TokenType.LeftParen || tokens[^1].Type == TokenType.Function))
				{
					tokens.Add(new Token(0.0));
				}

				if ("+-*/^".IndexOf(c) >= 0)
				{
					tokens.Add(new Token(TokenType.Operator, c.ToString()));
					i++;
					continue;
				}

				throw new FormatException($"Неожиданный символ: {c}");
			}
			return tokens;
		}

		private static List<Token> ToRpn(List<Token> tokens)
		{
			var output = new List<Token>();
			var stack = new Stack<Token>();
			foreach (var t in tokens)
			{
				switch (t.Type)
				{
					case TokenType.Number:
					case TokenType.Variable:
						output.Add(t);
						break;
					case TokenType.Function:
						stack.Push(t);
						break;
					case TokenType.Operator:
						while (stack.Count > 0 && stack.Peek().Type == TokenType.Operator)
						{
							var top = stack.Peek().Text;
							var (p1, r1) = Ops[t.Text];
							var (p2, _) = Ops[top];
							if ((!r1 && p1 <= p2) || (r1 && p1 < p2))
								output.Add(stack.Pop());
							else break;
						}
						stack.Push(t);
						break;
					case TokenType.LeftParen:
						stack.Push(t);
						break;
					case TokenType.RightParen:
						while (stack.Count > 0 && stack.Peek().Type != TokenType.LeftParen)
							output.Add(stack.Pop());
						if (stack.Count == 0)
							throw new FormatException("Несогласованные скобки");
						stack.Pop(); 
						if (stack.Count > 0 && stack.Peek().Type == TokenType.Function)
							output.Add(stack.Pop());
						break;
				}
			}
			while (stack.Count > 0)
			{
				var tt = stack.Pop();
				if (tt.Type is TokenType.LeftParen or TokenType.RightParen)
					throw new FormatException("Несогласованные скобки");
				output.Add(tt);
			}
			return output;
		}

		private static double EvalRpn(List<Token> rpn, double x)
		{
			var stack = new Stack<double>();
			foreach (var t in rpn)
			{
				switch (t.Type)
				{
					case TokenType.Number:
						stack.Push(t.Number);
						break;
					case TokenType.Variable:
						stack.Push(x);
						break;
					case TokenType.Operator:
						if (stack.Count < 2) throw new FormatException("Недостаточно операндов");
						double b = stack.Pop();
						double a = stack.Pop();
						double res = t.Text switch
						{
							"+" => a + b,
							"-" => a - b,
							"*" => a * b,
							"/" => b == 0 ? throw new DivideByZeroException("Деление на ноль") : a / b,
							"^" => Math.Pow(a, b),
							_ => throw new NotSupportedException($"Неизвестный оператор {t.Text}")
						};
						stack.Push(res);
						break;
					case TokenType.Function:
						if (stack.Count < 1) throw new FormatException("Недостаточно аргументов функции");
						double v = stack.Pop();
						double fv = t.Text.ToLowerInvariant() switch
						{
							"sin" => Math.Sin(v),
							"cos" => Math.Cos(v),
							"tan" => Math.Tan(v),
							"asin" => Math.Asin(v),
							"acos" => Math.Acos(v),
							"atan" => Math.Atan(v),
							"sqrt" => v < 0 ? double.NaN : Math.Sqrt(v),
							"abs" => Math.Abs(v),
							"ln" => Math.Log(v),
							"log" => Math.Log10(v),
							"exp" => Math.Exp(v),
							"cbrt" => Math.Cbrt(v),
							_ => throw new NotSupportedException($"Неизвестная функция {t.Text}")
						};
						stack.Push(fv);
						break;
				}
			}
			if (stack.Count != 1) throw new FormatException("Ошибка вычисления выражения");
			return stack.Pop();
		}
	}
}



