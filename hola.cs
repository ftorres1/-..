class Program 
{
    // ===== FUNCIONES =====

    static double f1(double x) => 6 * Math.Pow(x, 3) - 4 * Math.Pow(x, 2) + 6 * x - 11;
    static double df1(double x) => 18 * Math.Pow(x, 2) - 8 * x + 6;

    static double f2(double x) => 2 * Math.Pow(x, 4) + 5 * Math.Pow(x, 3) - 10 * Math.Pow(x, 2) + 5 * x - 7;
    static double df2(double x) => 8 * Math.Pow(x, 3) + 15 * Math.Pow(x, 2) - 20 * x + 5;

    // ===== BISECCIÓN =====

    static double Biseccion(Func<double, double> f, double a, double b, double tol = 1e-6, int maxIter = 100)
    {
        double c = a;

        for (int i = 0; i < maxIter; i++)
        {
            c = (a + b) / 2.0;

            if (Math.Abs(f(c)) < tol)
                break;

            if (f(a) * f(c) < 0)
                b = c;
            else
                a = c;
        }

        return c;
    }

    // ===== SECANTE =====

    static double Secante(Func<double, double> f, double x0, double x1, double tol = 1e-6, int maxIter = 100)
    {
        double x2 = x1;

        for (int i = 0; i < maxIter; i++)
        {
            if (Math.Abs(f(x1) - f(x0)) < 1e-12)
                break;

            x2 = x1 - f(x1) * (x1 - x0) / (f(x1) - f(x0));

            if (Math.Abs(x2 - x1) < tol)
                break;

            x0 = x1;
            x1 = x2;
        }

        return x2;
    }

    // ===== NEWTON-RAPHSON =====

    static double Newton(Func<double, double> f, Func<double, double> df, double x0, double tol = 1e-6, int maxIter = 100)
    {
        double x1 = x0;

        for (int i = 0; i < maxIter; i++)
        {
            if (Math.Abs(df(x1)) < 1e-12)
                break;

            double xNext = x1 - f(x1) / df(x1);

            if (Math.Abs(xNext - x1) < tol)
                return xNext;

            x1 = xNext;
        }

        return x1;
    }

    // ===== MAIN =====

    static void Main(string[] args)
    {
        Console.WriteLine("=== FUNCION 1 ===");
        Console.WriteLine($"Biseccion: {Biseccion(f1, 0, 2)}");
        Console.WriteLine($"Secante: {Secante(f1, 0, 2)}");
        Console.WriteLine($"Newton-Raphson: {Newton(f1, df1, 1)}");

        Console.WriteLine();
        Console.WriteLine("=== FUNCION 2 ===");
        Console.WriteLine($"Biseccion: {Biseccion(f2, 0, 2)}");
        Console.WriteLine($"Secante: {Secante(f2, 0, 2)}");
        Console.WriteLine($"Newton-Raphson: {Newton(f2, df2, 1)}");

        Console.WriteLine();
        Console.WriteLine("Presiona cualquier tecla para salir...");
        Console.ReadKey();
    }
}
