using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SimpleCalculator
{
    public partial class Form1 : Form
    {
        private string expression = string.Empty; // stores the expression excluding the current number, e.g. "5+"
        private string currentNumber = string.Empty; // stores the number being entered or the last result

        public Form1()
        {
            InitializeComponent();
            // Wire up digit buttons
            btn0.Click += Digit_Click;
            btn1.Click += Digit_Click;
            btn2.Click += Digit_Click;
            btn3.Click += Digit_Click;
            btn4.Click += Digit_Click;
            btn5.Click += Digit_Click;
            btn6.Click += Digit_Click;
            btn7.Click += Digit_Click;
            btn8.Click += Digit_Click;
            btn9.Click += Digit_Click;

            // Only wire plus operator for now
            btnPlus.Click += Operator_Click;

            button15.Click += Decimal_Click; // decimal point button
            btnEqual.Click += BtnEqual_Click;
            btnDel.Click += BtnDel_Click;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        // Clear (C) button - wired in designer to button2_Click
        private void button2_Click_Clear(object sender, EventArgs e)
        {
            txtExpression.Text = string.Empty;
            textBox1.Text = string.Empty;
            expression = string.Empty;
            currentNumber = string.Empty;
        }

        // The designer currently wires btnC to button2_Click. Keep compatibility by forwarding.
        private void button2_Click(object sender, EventArgs e)
        {
            button2_Click_Clear(sender, e);
        }



        private void Digit_Click(object sender, EventArgs e)
        {
            var btn = sender as Button;
            if (btn == null) return;
            // append digit to current number
            currentNumber += btn.Text;
            // show current number in textBox1 and full expression in txtExpression
            textBox1.Text = currentNumber;
            txtExpression.Text = expression + currentNumber;
        }

        private void Operator_Click(object sender, EventArgs e)
        {
            var btn = sender as Button;
            if (btn == null) return;

            // Only plus operator is wired here
            string op = "+";

            // If nothing entered and no current number, do nothing
            if (string.IsNullOrEmpty(currentNumber) && string.IsNullOrEmpty(expression)) return;

            // If currentNumber is empty but expression already ends with an operator, replace it
            if (string.IsNullOrEmpty(currentNumber) && expression.Length > 0)
            {
                // replace trailing operator with plus
                if ("+-*/".Contains(expression[expression.Length - 1]))
                {
                    expression = expression.Substring(0, expression.Length - 1) + op;
                }
            }
            else
            {
                // append current number and operator to expression
                // keep the previous number visible in textBox1
                var prev = currentNumber;
                expression = expression + currentNumber + op;
                currentNumber = string.Empty;
                txtExpression.Text = expression;
                // show previous number until user starts typing a new number
                textBox1.Text = prev;
                return;
            }

            // update displays: expression shown in txtExpression
            txtExpression.Text = expression;
        }

        private void Decimal_Click(object sender, EventArgs e)
        {
            // Only allow one decimal point in the current number
            if (currentNumber.Contains(".")) return;
            if (string.IsNullOrEmpty(currentNumber)) currentNumber = "0.";
            else currentNumber += ".";
            textBox1.Text = currentNumber;
            txtExpression.Text = expression + currentNumber;
        }

        private void BtnDel_Click(object sender, EventArgs e)
        {
            // Delete last char of current number if any
            if (!string.IsNullOrEmpty(currentNumber))
            {
                currentNumber = currentNumber.Substring(0, currentNumber.Length - 1);
                textBox1.Text = currentNumber;
                txtExpression.Text = expression + currentNumber;
                return;
            }

            // If current number empty, remove trailing operator from expression
            if (!string.IsNullOrEmpty(expression))
            {
                // remove last character (should be operator)
                expression = expression.Substring(0, Math.Max(0, expression.Length - 1));
                txtExpression.Text = expression;
            }
        }

        private void BtnEqual_Click(object sender, EventArgs e)
        {
            // Build full expression to evaluate
            string toEval = expression + currentNumber;
            if (string.IsNullOrWhiteSpace(toEval)) return;

            // If expression ends with an operator, remove it
            if (toEval.Length > 0 && "+-*/".Contains(toEval[toEval.Length - 1]))
            {
                toEval = toEval.Substring(0, toEval.Length - 1);
            }

            try
            {
                var table = new DataTable();
                var result = table.Compute(toEval, string.Empty);
                // Show full equation in txtExpression and result in textBox1
                txtExpression.Text = toEval + "=" + result.ToString();
                textBox1.Text = result.ToString();

                // Reset state: keep result as currentNumber so user can continue calculations
                expression = string.Empty;
                currentNumber = result.ToString();
            }
            catch (Exception)
            {
                textBox1.Text = "Error";
            }
        }
    }
}
