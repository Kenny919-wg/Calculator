using Calculator22;
using Lesson1;

Icalculator calc1 = new Calculator();

Console.Write("Пожалуйста введите 1-е число для суммирования");
double num1= double.Parse(Console.ReadLine());

Console.Write("Пожалуйста введите 2-е число для суммирования");
double num2= double.Parse(Console.ReadLine());

calc1.Div(num1, num2);