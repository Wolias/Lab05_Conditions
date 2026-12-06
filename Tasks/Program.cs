Console.WriteLine("Путь A - Комната с драконом");
Console.WriteLine("Путь B - Темный коридор");
Console.Write("Ваш выбор (A/B): ");
string path = Console.ReadLine().ToUpper();

if (path == "A") {
    Console.WriteLine("Загадка: Кто не дышит, но живёт?");
    string ans = Console.ReadLine().ToLower();
    if (ans == "рыба") Console.WriteLine("Дракон открыл дверь. Победа!");
    else Console.WriteLine("Дракон съел вас.");
} 
else if (path == "B") {
    Console.WriteLine("Дверь 1 - Сокровища");
    Console.WriteLine("Дверь 2 - Ловушка");
    Console.Write("Выберите дверь (1/2): ");
    string door = Console.ReadLine();
    if (door == "1") Console.WriteLine("Вы получили сокровища!");
    else Console.WriteLine("Ловушка с шипами! Вы погибли.");
}
else {
    Console.WriteLine("Вы остались стоять на месте.");
}