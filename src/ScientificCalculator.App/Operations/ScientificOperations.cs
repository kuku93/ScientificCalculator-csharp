namespace ScientificCalculator.App.Operations;

public static class ScientificOperations
{
    public static double Power(double baseValue, double exponent) => Math.Pow(baseValue, exponent);
    public static double SquareRoot(double value)
    {
        if (value < 0) 
            throw new ArgumentException("Cannot calculate square root of a negative number.");
    
        return Math.Sqrt(value);
    } 
    public static double Log(double value)
    {
        if (value <= 0) 
            throw new ArgumentException("Logarithm input must be greater than zero.");
    
        return Math.Log10(value);
    } 
}
