
Console.Write("Введите первое число: ");
double a = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите второе число: ");
double b = Convert.ToDouble(Console.ReadLine());

/*double t;
t = Math.Abs(x);
double z = Math.Round(t, 2);
double p;
p = Math.Pow(x, 2) * x;
double j = Math.Round(p, 2);
double r;
r = Math.Abs(x);
double m = Math.Round(r, 2);
double o;
o = Math.Abs(x) * x;
double c = Math.Round(o, 2);
double i;
i = Math.Sin(x);
double u;
u = Math.Pow(x, 2);
double a;
a = Math.Abs(x);*/

if (a < b)
{
    Console.WriteLine($"Минимальное: {a}. Максимальное: {b}.");
}
else if (b < a)
{
    Console.WriteLine($"Минимальное: {b}. Максимальное: {a}.");
}