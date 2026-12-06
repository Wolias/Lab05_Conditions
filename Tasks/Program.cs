Console.Write("Введите 1-е число: ");
double a = double.Parse(Console.ReadLine());
Console.Write("Введите 2-е число: ");
double b = double.Parse(Console.ReadLine());
Console.Write("Введите операцию (+, -, *, /): ");
char op = char.Parse(Console.ReadLine());

switch (op) {
    case '+': Console.WriteLine($"{a} + {b} = {a + b}"); break;
    case '-': Console.WriteLine($"{a} - {b} = {a - b}"); break;
    case '*': Console.WriteLine($"{a} * {b} = {a * b}"); break;
    case '/': Console.WriteLine($"{a} / {b} = {a / b}"); break;
    default: Console.WriteLine("Ошибка"); break;
}