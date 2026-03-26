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
            // Wire other arithmetic operators to the same handler
            btnMinus.Click += Operator_Click;
            btnMultiple.Click += Operator_Click;
            btnDivide.Click += Operator_Click;

            button15.Click += Decimal_Click; // decimal point button
            btnEqual.Click += BtnEqual_Click;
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
            txtExpression.Text = (expression + currentNumber).TrimEnd();
        }

        private void Operator_Click(object sender, EventArgs e)
        {
            var btn = sender as Button;
            if (btn == null) return;

            // Determine operator from the button text (display symbol)
            string displayOp = btn.Text;
            // Operators that may be displayed: +, -, X, ÷, %

            // If nothing entered and no current number, do nothing
            if (string.IsNullOrEmpty(currentNumber) && string.IsNullOrEmpty(expression)) return;

            // If currentNumber is empty but expression already ends with an operator, replace it
            if (string.IsNullOrEmpty(currentNumber) && expression.Length > 0)
            {
                var trimmed = expression.TrimEnd();
                if (trimmed.Length > 0 && "+-*/X÷%".Contains(trimmed[trimmed.Length - 1]))
                {
                    // replace last operator and ensure spacing
                    expression = trimmed.Substring(0, trimmed.Length - 1) + " " + displayOp + " ";
                    txtExpression.Text = expression;
                    return;
                }
            }

            // append current number and display operator to expression, ensuring spaces around operator
            var prev = currentNumber;
            expression = (expression + currentNumber).TrimEnd() + " " + displayOp + " ";
            currentNumber = string.Empty;
            txtExpression.Text = expression;
            // show previous number until user starts typing a new number
            textBox1.Text = prev;
        }

        private void Decimal_Click(object sender, EventArgs e)
        {
            // Only allow one decimal point in the current number
            if (currentNumber.Contains(".")) return;
            if (string.IsNullOrEmpty(currentNumber)) currentNumber = "0.";
            else currentNumber += ".";
            textBox1.Text = currentNumber;
            txtExpression.Text = (expression + currentNumber).TrimEnd();
        }

        private void BtnDel_Click(object sender, EventArgs e)
        {
            // Delete last char of current number if any
            if (!string.IsNullOrEmpty(currentNumber))
            {
                currentNumber = currentNumber.Substring(0, currentNumber.Length - 1);
                textBox1.Text = currentNumber;
                txtExpression.Text = (expression + currentNumber).TrimEnd();
                return;
            }

            // If current number empty, remove trailing operator from expression
            if (!string.IsNullOrEmpty(expression))
            {
                // remove last character (should be operator)
                expression = expression.Substring(0, Math.Max(0, expression.Length - 1));
                txtExpression.Text = expression.TrimEnd();
            }
        }

        private void BtnEqual_Click(object sender, EventArgs e)
        {
            string toEval = expression + currentNumber;
            if (string.IsNullOrWhiteSpace(toEval)) return;

            var trimmedEval = toEval.TrimEnd();
            if (trimmedEval.Length > 0 && "+-*/X÷%".Contains(trimmedEval[trimmedEval.Length - 1]))
            {
                trimmedEval = trimmedEval.Substring(0, trimmedEval.Length - 1);
            }
            toEval = trimmedEval;

            try
            {
                // 1. 연산자 변환
                var evalExpr = toEval.Replace("X", "*").Replace("÷", "/").Replace("%", "/");
                var table = new DataTable();

                // 2. 계산 실행
                var result = table.Compute(evalExpr, string.Empty);
                string resultStr = result.ToString();

                // 3. [핵심 수정] 0으로 나누기 및 오류 결과 체크
                // 결과가 무한대(∞), NaN(Not a Number)인 경우 "Error" 출력
                if (resultStr.Contains("∞") || resultStr.ToLower().Contains("infinity") || resultStr.ToLower().Contains("nan"))
                {
                    textBox1.Text = "Error";
                    expression = string.Empty; // 상태 초기화
                    currentNumber = string.Empty;
                }
                else
                {
                    // 정상적인 계산 결과 출력
                    txtExpression.Text = toEval + " = " + resultStr;
                    textBox1.Text = resultStr;
                    expression = string.Empty;
                    currentNumber = resultStr; // 결과값을 가지고 다음 연산 가능
                }
            }
            catch (Exception)
            {
                // 그 외 예외 발생 시 "Error" 출력
                textBox1.Text = "Error";
                expression = string.Empty;
                currentNumber = string.Empty;
            }
        }
    }
}
