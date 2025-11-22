namespace CalculatorLib
{
    public class Calculator
    {
        public double Add(double a, double b) => a + b;
        public double Subtract(double a, double b) => a - b;
        public double Multiply(double a, double b) => a * b;
        public double Divide(double a, double b) => a / b; 
        public double Power(double a, double b) => Math.Pow(a, b);
        public double Mod(double a, double b) => a % b;
        public double Sqrt(double a) => Math.Sqrt(a); 
    }
}