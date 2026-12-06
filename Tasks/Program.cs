Console.Write("Введите 1-е число: ");
int a = int.Parse(Console.ReadLine());
Console.Write("Введите 2-е число: ");
int b = int.Parse(Console.ReadLine());
Console.Write("Введите 3-е число: ");
int c = int.Parse(Console.ReadLine());

int sum = 0;
if (a > 0) sum += a;
if (b > 0) sum += b;
if (c > 0) sum += c;

Console.WriteLine("Сумма: " + sum);