namespace CalculatorLib
{
    public static class Validator
    {
        public static bool IsExit(string input) => input.Trim().ToLower() == "exit";
        public static bool IsClear(string input) => input.Trim().ToLower() == "clear";
        public static bool TryParseNumber(string input, out double number) => double.TryParse(input, out number);
        public static bool CanDivide(double divisor) => divisor != 0;
        public static bool CanSqrt(double value) => value >= 0;
        public static bool IsValidOperation(string choice) =>
            choice is "1" or "2" or "3" or "4" or "5" or "6" or "7" or "8";
    }
}
