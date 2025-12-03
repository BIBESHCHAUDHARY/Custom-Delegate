// Delegate for calculation operations
delegate int Calculate(int a, int b);

// Delegate for discount strategies
delegate double DiscountStrategy(double price);

class Program
{
    // Methods for Calculate delegate
    static int Add(int a, int b)
    {
        return a + b;
    }

    static int Subtract(int a, int b)
    {
        return a - b;
    }

    // Discount methods for DiscountStrategy delegate
    static double FestivalDiscount(double price)
    {
        return price * 0.80; // 20% off
    }

    static double SeasonalDiscount(double price)
    {
        return price * 0.90; // 10% off
    }

    static double NoDiscount(double price)
    {
        return price; // No discount, return price as is
    }

    static void Main(string[] args)
    {
        Console.WriteLine("=== Calculate Delegate Demo ===\n");

        // Create delegate instances
        Calculate addDelegate = Add;
        Calculate subtractDelegate = Subtract;

        int num1 = 15;
        int num2 = 7;

        // Use delegate to call Add method
        int sum = addDelegate(num1, num2);
        Console.WriteLine($"Add({num1}, {num2}) = {sum}");

        // Use delegate to call Subtract method
        int difference = subtractDelegate(num1, num2);
        Console.WriteLine($"Subtract({num1}, {num2}) = {difference}");

        // Demonstrate using the same delegate variable for different methods
        Calculate calc = Add;
        Console.WriteLine($"Using delegate variable: {calc(num1, num2)}");
        
        calc = Subtract;
        Console.WriteLine($"Using delegate variable: {calc(num1, num2)}");

        Console.WriteLine("\n=== Discount Strategy Delegate Demo ===\n");

        // Create delegate instances for discount strategies
        DiscountStrategy festivalDiscount = FestivalDiscount;
        DiscountStrategy seasonalDiscount = SeasonalDiscount;
        DiscountStrategy noDiscount = NoDiscount;

        double originalPrice = 100.0;

        // Apply different discount strategies
        double festivalPrice = festivalDiscount(originalPrice);
        Console.WriteLine($"Original Price: ${originalPrice:F2}");
        Console.WriteLine($"Festival Discount (20% off): ${festivalPrice:F2}");

        double seasonalPrice = seasonalDiscount(originalPrice);
        Console.WriteLine($"Seasonal Discount (10% off): ${seasonalPrice:F2}");

        double noDiscountPrice = noDiscount(originalPrice);
        Console.WriteLine($"No Discount: ${noDiscountPrice:F2}");

        // Demonstrate using delegate array or list
        Console.WriteLine("\n=== Applying All Discount Strategies ===\n");
        DiscountStrategy[] strategies = { FestivalDiscount, SeasonalDiscount, NoDiscount };
        string[] strategyNames = { "Festival Discount", "Seasonal Discount", "No Discount" };

        for (int i = 0; i < strategies.Length; i++)
        {
            double discountedPrice = strategies[i](originalPrice);
            Console.WriteLine($"{strategyNames[i]}: ${discountedPrice:F2}");
        }
    }
}
