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
            this.KeyPreview = true; // 키보드 입력을 폼이 먼저 받도록 설정
            this.KeyDown += Form1_KeyDown;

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
            btnCE.Click += BtnCE_Click;
            btnDel.Click += BtnDel_Click;
            btnPM.Click += BtnPM_Click;
            btnPar.Click += btnPar_Click;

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

        // 1. CE 버튼: 마지막으로 입력 중인 숫자(피연산자)를 통째로 삭제
        private void BtnCE_Click(object sender, EventArgs e)
        {
            // 현재 입력 중인 숫자를 초기화
            currentNumber = string.Empty;

            // 화면 갱신: 현재 입력 칸은 비우고, 전체 식은 이전 연산자까지만 표시
            textBox1.Text = "0";
            txtExpression.Text = expression.TrimEnd();
        }

        // 2. Del 버튼: 마지막에 입력한 글자 하나만 삭제
        private void BtnDel_Click(object sender, EventArgs e)
        {
            // 현재 입력 중인 숫자가 있다면 마지막 한 글자 삭제
            if (!string.IsNullOrEmpty(currentNumber))
            {
                currentNumber = currentNumber.Substring(0, currentNumber.Length - 1);

                // 삭제 후 빈 문자열이 되면 0으로 표시
                textBox1.Text = string.IsNullOrEmpty(currentNumber) ? "0" : currentNumber;
                txtExpression.Text = (expression + currentNumber).TrimEnd();
            }
            // (선택 사항) 만약 숫자가 없고 연산자만 있는 상태에서 지우고 싶다면 
            // 기존 코드의 expression 삭제 로직을 유지할 수 있습니다.
        }

        // 3. PM 버튼: 현재 입력 중인 숫자의 부호(+/-)를 반전
        private void BtnPM_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentNumber) || currentNumber == "0") return;

            // 숫자가 마이너스로 시작하면 제거, 아니면 앞에 붙임
            if (currentNumber.StartsWith("-"))
            {
                currentNumber = currentNumber.Substring(1);
            }
            else
            {
                currentNumber = "-" + currentNumber;
            }

            textBox1.Text = currentNumber;
            txtExpression.Text = (expression + currentNumber).TrimEnd();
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

        private int openParenthesesCount = 0; // 열린 괄호 개수 추적

        private void btnPar_Click(object sender, EventArgs e)
        {
            // 1. 괄호를 열어야 하는 경우: 숫자가 없거나, 마지막이 연산자/열린 괄호일 때
            if (string.IsNullOrEmpty(currentNumber) || "+-*/X÷%(".Contains(txtExpression.Text.LastOrDefault()))
            {
                currentNumber += "(";
                openParenthesesCount++;
            }
            // 2. 괄호를 닫아야 하는 경우: 열린 괄호가 있고, 마지막이 숫자나 닫힌 괄호일 때
            else if (openParenthesesCount > 0)
            {
                currentNumber += ")";
                openParenthesesCount--;
            }

            textBox1.Text = currentNumber;
            txtExpression.Text = (expression + currentNumber).TrimEnd();
        }

        // Form1_KeyDown 이벤트를 생성하여 연결하세요
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                // 숫자패드 및 상단 숫자키
                case Keys.NumPad0: case Keys.D0: btn0.PerformClick(); break;
                case Keys.NumPad1: case Keys.D1: btn1.PerformClick(); break;
                case Keys.NumPad2: case Keys.D2: btn2.PerformClick(); break;
                case Keys.NumPad3: case Keys.D3: btn3.PerformClick(); break;
                case Keys.NumPad4: case Keys.D4: btn4.PerformClick(); break;
                case Keys.NumPad5: case Keys.D5: btn5.PerformClick(); break;
                case Keys.NumPad6: case Keys.D6: btn6.PerformClick(); break;
                case Keys.NumPad7: case Keys.D7: btn7.PerformClick(); break;
                case Keys.NumPad8: case Keys.D8: btn8.PerformClick(); break;
                case Keys.NumPad9: case Keys.D9: btn9.PerformClick(); break;

                // 연산자
                case Keys.Add: btnPlus.PerformClick(); break;
                case Keys.Subtract: btnMinus.PerformClick(); break;
                case Keys.Multiply: btnMultiple.PerformClick(); break;
                case Keys.Divide: btnDivide.PerformClick(); break;
                case Keys.Decimal: button15.PerformClick(); break; // 소수점

                // 기능키
                case Keys.Enter: btnEqual.PerformClick(); break;
                case Keys.Back: btnDel.PerformClick(); break;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
