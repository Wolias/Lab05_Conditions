// // // Console.Write("Введите число: ");
// // // int number = int.Parse(Console.ReadLine());
// // // if (number > 0) {
// // //     Console.WriteLine("Число положительное.");
// // // }
// // // else if (number < 0) {
// // //     Console.WriteLine("Число отрицательное.");
// // // }
// // // else {
// // //     Console.WriteLine("Число равно нулю.");
// // // }
// // // Console.Write("Введите балл (0-100): ");
// // // int score = int.Parse(Console.ReadLine());
// // // if (score >= 91) {
// // //     Console.WriteLine("Оценка: Отлично (5)");
// // // }
// // // else if (score >= 71) {
// // //     Console.WriteLine("Оценка: Хорошо (4)");
// // // }
// // // else if (score >= 51) {
// // //     Console.WriteLine("Оценка: Удовлетворительно (3)");
// // // }
// // // else {
// // //     Console.WriteLine("Оценка: Неудовлетворительно (2)");
// // // }
// // // Console.Write("Посещаемость хорошая? (true/false): ");
// // // bool goodAttendance = bool.Parse(Console.ReadLine());
// // // Console.Write("Оценки хорошие? (true/false): ");
// // // bool goodGrades = bool.Parse(Console.ReadLine());

// // // if (goodAttendance && goodGrades) {
// // //     Console.WriteLine("Допуск к экзамену получен. Отличная работа!");
// // // }
// // // else if (goodAttendance && !goodGrades) {
// // //     Console.WriteLine("Допуск получен, но стоит подтянуть оценки.");
// // // }
// // // else if (!goodAttendance && goodGrades) {
// // //     Console.WriteLine("Нужно улучшить посещаемость для допуска.");
// // // }
// // // else {
// // //     Console.WriteLine("К сожалению, допуск не получен.");
// // // }
// // Console.Write("Введите ваш возраст: ");
// // int age = int.Parse(Console.ReadLine());
// // string ageGroup = age >= 18 ? "совершеннолетний" : "несовершеннолетний";
// // Console.WriteLine($"Вы {ageGroup}.");

// // Console.Write("\nВведите температуру за окном (°C): ");
// // double temp = double.Parse(Console.ReadLine());
// // string weather = temp >= 20 ? "тепло" : (temp >= 0 ? "прохладно" : "мороз");
// // Console.WriteLine($"За окном {weather}.");

// // Console.Write("\nВведите число: ");
// // int n = int.Parse(Console.ReadLine());
// // string parity = n % 2 == 0 ? "чётное" : "нечётное";
// // Console.WriteLine($"Число {n} - {parity}.");
// Console.WriteLine("Меню:");
// Console.WriteLine("1 - Приветствие");
// Console.WriteLine("2 - Дата");
// Console.WriteLine("3 - Время");
// Console.WriteLine("4 - Выход");
// Console.Write("Выберите пункт: ");
// int choice = int.Parse(Console.ReadLine());

// switch (choice) {
//     case 1: Console.WriteLine("Привет, студент!"); break;
//     case 2: Console.WriteLine("Сегодня отличный день для учёбы."); break;
//     case 3: Console.WriteLine("Время летит быстро."); break;
//     case 4: Console.WriteLine("До свидания!"); break;
//     default: Console.WriteLine("Неизвестный пункт меню."); break;
// }
// Console.Write("\nВведите номер дня недели (1-7): ");
// int dayNumber = int.Parse(Console.ReadLine());
// switch (dayNumber) {
//     case 1:
//     case 2:
//     case 3:
//     case 4:
//     case 5:
//         Console.WriteLine("Рабочий день - пора учиться!");
//         break;
//     case 6:
//     case 7:
//         Console.WriteLine("Выходной - заслуженный отдых.");
//         break;
//     default:
//         Console.WriteLine("Такого дня не существует.");
//         break;
// }
// Console.Write("\nВведите номер месяца (1-12): ");
// int month = int.Parse(Console.ReadLine());
// switch (month) {
//     case 12:
//     case 1:
//     case 2:
//         Console.WriteLine("Зима");
//         break;
//     case 3:
//     case 4:
//     case 5:
//         Console.WriteLine("Весна");
//         break;
//     case 6:
//     case 7:
//     case 8:
//         Console.WriteLine("Лето");
//         break;
//     case 9:
//     case 10:
//     case 11:
//         Console.WriteLine("Осень");
//         break;
//     default:
//         Console.WriteLine("Некорректный номер месяца.");
//         break;
// }
Random random = new Random();
int secret = random.Next(1, 101);

int attempts = 0;
bool guessed = false;

Console.WriteLine("Угадай число (1-100)");
Console.WriteLine("Я загадал число. Попробуй угадать!");

while (!guessed) {
    Console.Write($"Попытка {attempts + 1}. Твой вариант: ");
    string input = Console.ReadLine();

    if (!int.TryParse(input, out int guess)) {
        Console.WriteLine("!!! Введи целое число, а не текст!");
        continue;
    }

    if (guess < 1 || guess > 100) {
        Console.WriteLine("Число должно быть от 1 до 100. Попробуй ещё раз.");
        continue;
    }

    attempts++;

    if (guess == secret) {
        guessed = true;

        string result = attempts <= 7
            ? $"Отличный результат! Всего {attempts} попыток."
            : $"Число найдено за {attempts} попыток. Можно лучше!";

        Console.WriteLine($"🏆 Правильно! Загаданное число: {secret}");
        Console.WriteLine($"{result}");
    }
    else {
        int difference = Math.Abs(secret - guess);
        Console.WriteLine(GetHint(difference));

        if (guess < secret) {
            Console.WriteLine("Загаданное число больше.");
        }
        else {
            Console.WriteLine("Загаданное число меньше.");
        }
    }
}

string GetHint(int difference) {
    switch (difference) {
        case <= 3:
            return "🔥 Горячо!";
        case <= 10:
            return "🔥 Тепло.";
        case <= 25:
            return "🔥 Прохладно.";
        default:
            return "❄️ Холодно!";
    }
}