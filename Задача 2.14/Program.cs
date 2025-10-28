
Console.Write("Введите длину первого катета: ");
double x = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите длину второго катета: ");
double y = Convert.ToDouble(Console.ReadLine());

double a1;
a1 = Math.Sqrt(Math.Pow(x, 2) + Math.Pow(y, 2));

Console.WriteLine($"При длине перврого катета равном {x} и длине второго катета равном {y}, гипотенуза равна {a1}");