using System;


public delegate int BinaryOperation(int a, int b);
public static class Calculator
{
    public static int Add(int a, int b) => a + b;
    public static int Multiply(int a, int b) => a * b;
}
public static class Program
{
    public static void Main()
    {
        BinaryOperation op = Calculator.Add;
        Console.WriteLine($"Add: {op(7, 5)}");
        op = Calculator.Multiply;
        Console.WriteLine($"Multiply: {op(7, 5)}");
        BinaryOperation explicitOp = new BinaryOperation(Calculator.Add);
        Console.WriteLine($"Explicit: {explicitOp.Invoke(2, 3)}");
    }
}
