using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
       
            class Statistics
{
    static void Main()
    {
        double[] numbers = { 115, 182, 191, 31, 196, 1099, 5, 172, 10, 179,
                             83, 21, 20, 21, 186, 177, 195, 193, 188, 199,
                             62, 109, 105, 183, 110 };

        int n = numbers.Length;
        double[] sorted = numbers.OrderBy(x => x).ToArray();

        // (i) Mean
        double mean = numbers.Average();
        Console.WriteLine($"(i)   Mean              = {mean:F2}");

        // (ii) Mode
        var mode = numbers.GroupBy(x => x).OrderByDescending(g => g.Count()).First().Key;
        Console.WriteLine($"(ii)  Mode              = {mode}");

        // (iii) Median
        double median = (n % 2 == 0) ? (sorted[n/2-1] + sorted[n/2]) / 2.0 : sorted[n/2];
        Console.WriteLine($"(iii) Median            = {median:F2}");

        // (iv) Variance
        double variance = numbers.Average(x => Math.Pow(x - mean, 2));
        Console.WriteLine($"(iv)  Variance          = {variance:F2}");

        // دالة البيرسنتايل
        double Percentile(double[] data, double p)
        {
            double index = (p / 100.0) * (data.Length - 1);
            int lower = (int)Math.Floor(index);
            int upper = (int)Math.Ceiling(index);
            if (lower == upper) return data[lower];
            return data[lower] + (index - lower) * (data[upper] - data[lower]);
        }

        // (v) P20
        Console.WriteLine($"(v)   P20               = {Percentile(sorted, 20):F2}");

        // (vi) P50
        Console.WriteLine($"(vi)  P50               = {Percentile(sorted, 50):F2}");

        // (vii) Q3
        double q3 = Percentile(sorted, 75);
        Console.WriteLine($"(vii) Third Quartile    = {q3:F2}");

        // (viii) Q2
        Console.WriteLine($"(viii)Second Quartile   = {Percentile(sorted, 50):F2}");

        // (ix) Q3
        Console.WriteLine($"(ix)  Third Quartile    = {q3:F2}");

        // (x) Range
        Console.WriteLine($"(x)   Range             = {sorted[n-1] - sorted[0]:F2}");

        // (xi) IQR
        double q1 = Percentile(sorted, 25);
        Console.WriteLine($"(xi)  IQR               = {q3 - q1:F2}");

        // (xii) Standard Deviation
        Console.WriteLine($"(xii) Std Deviation     = {Math.Sqrt(variance):F2}");

        // (xiii) Summation
        Console.WriteLine($"(xiii)Summation         = {numbers.Sum():F2}");
    }
}
        }
    
