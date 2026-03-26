# (C# 코딩) Simple Calculator

## 개요
- C# 프로그래밍 학습
- 1줄 소개: 사칙연산을 수행하는 계산기 프로그램을 만들어봅니다.
- 사용한 플랫폼:
  - C#, .NET Windows Forms, Visual Studio
- 사용한 컨트롤:
  - TextBox, Button

## 실행 화면 (과제1)
![과제1 실행화면](img/Cal_img_1.png)

### 목표
- 컨트롤 배치와 기본적인 속성 설정
- 입력 내용을 2가지 방법으로 표시하는 기능 구현
- 계산기의 더하기 기능 구현

### 구현 내용과 기능 설명
- TextBox(입력 및 결과 표시), Button(숫자 및 연산 버튼)을 배치하였다.
- 숫자 버튼 클릭 시 Click 이벤트(Digit_Click)를 통해 입력값이 currentNumber에 누적되도록 구현하였다.
- 입력된 숫자는 textBox1에는 현재 값으로 표시되고, txtExpression에는 전체 수식 형태로 함께 표시되도록 구현하였다.
- 두 개의 값을 더하는 연산은 문자열 형태의 수식을 만든 뒤 DataTable의 Compute() 메서드를 활용하여 계산하였다.
- 계산 결과는 txtExpression에는 "수식=결과" 형태로 출력하고, textBox1에는 결과값만 출력하도록 구현하였다.
- 계산 이후 결과값을 currentNumber에 다시 저장하여 연속 계산이 가능하도록 설계하였다.