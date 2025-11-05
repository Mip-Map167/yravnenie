namespace yravnenie
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

		private static double ParseDouble(string text)
		{
			if (text is null) throw new ArgumentNullException(nameof(text));
			text = text.Trim().Replace(',', '.');
			if (double.TryParse(text, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out double v))
				return v;
			throw new FormatException($"Не удалось разобрать число: {text}");
		}

		private void btnSolveBisection_Click(object? sender, EventArgs e)
		{
			try
			{
				listBisection.Items.Clear();
				string fx = txtFx.Text;
				double a = ParseDouble(txtA.Text);
				double b = ParseDouble(txtB.Text);
				double eps = ParseDouble(txtEps.Text);
				if (eps <= 0) throw new ArgumentException("ε должно быть > 0");
				if (a >= b) throw new ArgumentException("a должно быть < b");

				double fa = ExpressionEvaluator.Evaluate(fx, a);
				double fb = ExpressionEvaluator.Evaluate(fx, b);
				if (double.IsNaN(fa) || double.IsNaN(fb)) throw new Exception("f(a) или f(b) не число");
				if (fa * fb > 0) throw new Exception("На концах отрезка знаки f(a) и f(b) совпадают. Метод дихотомии не применим.");

				int k = 0;
				while ((b - a) > eps && k < 100000)
				{
					double c = 0.5 * (a + b);
					double fc = ExpressionEvaluator.Evaluate(fx, c);
					var lvi = new ListViewItem(new[]
					{
						k.ToString(),
						a.ToString("G6"),
						b.ToString("G6"),
						c.ToString("G6"),
						fc.ToString("G6"),
						(b-a).ToString("G6")
					});
					listBisection.Items.Add(lvi);
					if (fa * fc <= 0)
					{
						b = c;
						fb = fc;
					}
					else
					{
						a = c;
						fa = fc;
					}
					k++;
				}
				double root = 0.5 * (a + b);
				labelRootBisection.Text = $"Корень ≈ {root:G10}, итераций: {k}";
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void btnSolveFixed_Click(object? sender, EventArgs e)
		{
			try
			{
				listFixed.BeginUpdate();
				listFixed.Items.Clear();
				string gx = txtGx.Text;
				double xk = ParseDouble(txtX0.Text);
				double eps = ParseDouble(txtEps2.Text);
				if (eps <= 0) throw new ArgumentException("ε должно быть > 0");

				// Проверка сжимаемости: оценим g'(x0) численно
				double h = Math.Max(1e-6, Math.Abs(xk) * 1e-6);
				double g1 = ExpressionEvaluator.Evaluate(gx, xk + h);
				double g0 = ExpressionEvaluator.Evaluate(gx, xk - h);
				double gprime = Math.Abs((g1 - g0) / (2 * h));
				if (double.IsFinite(gprime) && gprime >= 1)
				{
					var cont = MessageBox.Show(this,
						$"Предупреждение: |g'(x0)| ≈ {gprime:F3} ≥ 1. Возможна расходимость. Продолжить?",
						"Предупреждение",
						MessageBoxButtons.YesNo,
						MessageBoxIcon.Warning);
					if (cont == DialogResult.No)
						return;
				}

				int k = 0;
				int maxIterations = 20000;
				int maxRows = 20000; // показываем все итерации до лимита
				int displayEvery = 1; // писать каждую итерацию
				int rows = 0;
				double prevDelta = double.PositiveInfinity;
				while (k < maxIterations)
				{
					double gxk = ExpressionEvaluator.Evaluate(gx, xk);
					if (double.IsNaN(gxk) || double.IsInfinity(gxk))
						throw new Exception("g(x) вернуло не число или бесконечность. Итерации остановлены.");
					double xnext = gxk;
					double delta = Math.Abs(xnext - xk);
					if ((k % displayEvery == 0) && rows < maxRows)
					{
						var lvi = new ListViewItem(new[]
						{
							k.ToString(),
							xk.ToString("G10"),
							gxk.ToString("G10"),
							delta.ToString("G10")
						});
						listFixed.Items.Add(lvi);
						rows++;
					}
					if (delta < eps) { xk = xnext; break; }
					
					if (delta > 1e12 || Math.Abs(xnext) > 1e12)
						throw new Exception("Итерации расходятся (значения выходят за допустимые пределы).");
					
					if (delta > prevDelta * 5 && k > 10)
						throw new Exception("Похоже на расходимость: приращение растёт. Попробуйте другую g(x) или x0.");
					prevDelta = delta;
					xk = xnext;
					k++;
				}
				labelRootFixed.Text = $"Фикс. точка ≈ {xk:G10}, итераций: {k}{(k>=maxIterations?" (достигнут лимит)":"")}";
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
			finally
			{
				listFixed.EndUpdate();
			}
		}
    }
}
