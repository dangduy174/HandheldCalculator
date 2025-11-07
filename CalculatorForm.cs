using System;
using System.Drawing;
using System.Windows.Forms;

namespace HandheldCalculator
{
    public class CalculatorForm : Form
    {
        // ====== Style constants ======
        private static readonly Font DisplayFont = new(FontFamily.GenericSansSerif, 26f, FontStyle.Bold);
        private static readonly Font KeyFont     = new(FontFamily.GenericSansSerif, 16f, FontStyle.Bold);

        private static readonly Color ClrNumber   = Color.WhiteSmoke;
        private static readonly Color ClrOperator = Color.FromArgb(218, 230, 246); // Light steel blue
        private static readonly Color ClrControl  = Color.FromArgb(236, 236, 236);
        private static readonly Color ClrEquals   = Color.FromArgb(255, 207, 64);  // Accent

        // ====== Controls ======
        private readonly TextBox display = new();
        private readonly TableLayoutPanel grid = new();

        // Logic
        private readonly CalculatorLogic logic = new();

        public CalculatorForm()
        {
            // Form frame
            Text = "Handheld Calculator";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(360, 560);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            // Keyboard
            KeyPreview = true;
            KeyDown += OnKeyDown;

            // Display
            display.ReadOnly = true;
            display.TextAlign = HorizontalAlignment.Right;
            display.Font = DisplayFont;
            display.Dock = DockStyle.Top;
            display.Height = 72;
            display.BorderStyle = BorderStyle.FixedSingle;
            display.BackColor = Color.AliceBlue;
            display.TabStop = false; // tránh focus khung text khi dùng phím

            // Grid
            grid.Dock = DockStyle.Fill;
            grid.Padding = new Padding(8);
            grid.ColumnCount = 4;
            grid.RowCount = 5;
            for (int c = 0; c < 4; c++) grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            for (int r = 0; r < 5; r++) grid.RowStyles.Add(new RowStyle(SizeType.Percent, 20));

            // Layout
            Controls.Add(grid);
            Controls.Add(display);

            BuildKeys();
            UpdateDisplay();
        }

        private void BuildKeys()
        {
            // Row 0
            AddKey("C",  0, 0, style: KeyStyle.Control);
            AddKey("±",  1, 0, style: KeyStyle.Control);
            AddKey("%",  2, 0, style: KeyStyle.Control);
            AddKey("⌫",  3, 0, style: KeyStyle.Control);

            // Row 1
            AddKey("7", 0, 1);
            AddKey("8", 1, 1);
            AddKey("9", 2, 1);
            AddKey("÷", 3, 1, style: KeyStyle.Operator);

            // Row 2
            AddKey("4", 0, 2);
            AddKey("5", 1, 2);
            AddKey("6", 2, 2);
            AddKey("×", 3, 2, style: KeyStyle.Operator);

            // Row 3
            AddKey("1", 0, 3);
            AddKey("2", 1, 3);
            AddKey("3", 2, 3);
            AddKey("-", 3, 3, style: KeyStyle.Operator);

            // Row 4 (“0” span 2 columns)
            var btn0 = AddKey("0", 0, 4);
            grid.SetColumnSpan(btn0, 2);

            AddKey(".", 2, 4);
            AddKey("=", 3, 4, style: KeyStyle.Equals);

            // Operator column (+) đặt riêng bên phải cho rõ
            var plus = AddKey("+", 3, 3, style: KeyStyle.Operator);
            grid.Controls.Remove(plus);
            grid.Controls.Add(plus, 3, 4); // chuyển “+” xuống cùng cột với '=', nhìn cân
        }

        private enum KeyStyle { Number, Operator, Control, Equals }

        private Button AddKey(string text, int col, int row, KeyStyle style = KeyStyle.Number)
        {
            var b = new Button
            {
                Text = text,
                Dock = DockStyle.Fill,
                Margin = new Padding(6),
                Font = KeyFont,
                FlatStyle = FlatStyle.Flat,
                TabStop = false
            };

            // Style by group
            var back = style switch
            {
                KeyStyle.Operator => ClrOperator,
                KeyStyle.Control  => ClrControl,
                KeyStyle.Equals   => ClrEquals,
                _ => ClrNumber
            };

            b.BackColor = back;
            b.FlatAppearance.BorderColor = Color.Gainsboro;
            b.FlatAppearance.BorderSize  = 1;
            b.FlatAppearance.MouseDownBackColor = ControlPaint.Light(back, .05f);
            b.FlatAppearance.MouseOverBackColor = ControlPaint.Light(back, .08f);

            b.Click += OnButtonClick;
            grid.Controls.Add(b, col, row);
            return b;
        }

        private void UpdateDisplay() => display.Text = logic.Display;

        private void OnButtonClick(object? sender, EventArgs e)
        {
            var t = ((Button)sender!).Text;

            if (t.Length == 1 && char.IsDigit(t[0]))
            { logic.AppendDigit(t[0]); UpdateDisplay(); return; }

            switch (t)
            {
                case ".": logic.AppendDigit('.'); break;
                case "+": logic.SetOperator("+"); break;
                case "-": logic.SetOperator("-"); break;
                case "×": logic.SetOperator("×"); break;
                case "÷": logic.SetOperator("÷"); break;
                case "=": logic.ComputeEquals(); break;
                case "C": logic.ClearAll(); break;
                case "±": logic.ToggleSign(); break;
                case "%": logic.ApplyPercent(); break;
                case "⌫": logic.Backspace(); break;
            }

            UpdateDisplay();
        }

        // ==== Keyboard support ====
        private void OnKeyDown(object? sender, KeyEventArgs e)
        {
            // numbers
            if ((e.KeyCode >= Keys.D0 && e.KeyCode <= Keys.D9) && !e.Shift)
            { char ch = (char)('0' + (e.KeyCode - Keys.D0)); logic.AppendDigit(ch); UpdateDisplay(); e.SuppressKeyPress = true; return; }

            if (e.KeyCode >= Keys.NumPad0 && e.KeyCode <= Keys.NumPad9)
            { char ch = (char)('0' + (e.KeyCode - Keys.NumPad0)); logic.AppendDigit(ch); UpdateDisplay(); e.SuppressKeyPress = true; return; }

            if (e.KeyCode == Keys.OemPeriod || e.KeyCode == Keys.Decimal)
            { logic.AppendDigit('.'); UpdateDisplay(); e.SuppressKeyPress = true; return; }

            // ops
            if (e.KeyCode == Keys.Add || (e.KeyCode == Keys.Oemplus && e.Shift))
            { logic.SetOperator("+"); UpdateDisplay(); e.SuppressKeyPress = true; return; }
            if (e.KeyCode == Keys.Subtract || e.KeyCode == Keys.OemMinus)
            { logic.SetOperator("-"); UpdateDisplay(); e.SuppressKeyPress = true; return; }
            if (e.KeyCode == Keys.Multiply)
            { logic.SetOperator("×"); UpdateDisplay(); e.SuppressKeyPress = true; return; }
            if (e.KeyCode == Keys.Divide || (e.KeyCode == Keys.OemQuestion && e.Shift))
            { logic.SetOperator("÷"); UpdateDisplay(); e.SuppressKeyPress = true; return; }

            // control
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Return)
            { logic.ComputeEquals(); UpdateDisplay(); e.SuppressKeyPress = true; return; }
            if (e.KeyCode == Keys.Back)
            { logic.Backspace(); UpdateDisplay(); e.SuppressKeyPress = true; return; }
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete)
            { logic.ClearAll(); UpdateDisplay(); e.SuppressKeyPress = true; return; }
            if (e.KeyCode == Keys.P)
            { logic.ApplyPercent(); UpdateDisplay(); e.SuppressKeyPress = true; return; }
            if (e.KeyCode == Keys.N)
            { logic.ToggleSign(); UpdateDisplay(); e.SuppressKeyPress = true; return; }
        }
    }
}

