using System;

namespace HandheldCalculator
{
    public class CalculatorLogic
    {
        private decimal? lastValue;
        private string? pendingOp;
        private bool justEvaluated;

        public string Display { get; private set; } = "0";

        public void ClearAll()
        {
            lastValue = null;
            pendingOp = null;
            justEvaluated = false;
            Display = "0";
        }

        public void Backspace()
        {
            Display = Display.Length > 1 ? Display[..^1] : "0";
        }

        public void AppendDigit(char ch)
        {
            if (justEvaluated)
            {
                Display = "0";
                justEvaluated = false;
            }

            if (ch == '.')
            {
                if (!Display.Contains('.')) Display += ".";
                return;
            }

            if (Display == "0") Display = "";
            Display += ch;
        }

        public void ToggleSign()
        {
            if (Display.StartsWith("-")) Display = Display[1..];
            else if (Display != "0") Display = "-" + Display;
        }

        public void ApplyPercent()
        {
            if (decimal.TryParse(Display, out var v))
                Display = (v / 100m).ToString();
        }

        public void SetOperator(string op)
        {
            if (!decimal.TryParse(Display, out var cur)) cur = 0;

            if (lastValue is null)
            {
                lastValue = cur;
            }
            else if (pendingOp is not null)
            {
                lastValue = Evaluate(pendingOp, lastValue.Value, cur);
                Display = lastValue.Value.ToString();
            }

            pendingOp = op;
            justEvaluated = true;
        }

        public void ComputeEquals()
        {
            if (pendingOp is null) return;

            if (!decimal.TryParse(Display, out var cur)) cur = 0;

            var result = Evaluate(pendingOp, lastValue ?? 0, cur);
            Display = result.ToString();

            lastValue = result;
            pendingOp = null;
            justEvaluated = true;
        }

        private static decimal Evaluate(string op, decimal a, decimal b) => op switch
        {
            "+" => a + b,
            "-" => a - b,
            "×" or "*" => a * b,
            "÷" or "/" => b == 0 ? 0 : a / b,
            _ => b
        };
    }
}

