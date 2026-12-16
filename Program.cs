using System;

namespace HabitCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            bool running = true;

            while (running)
            {
                PrintMenu();
                Console.Write("Выберите пункт меню (0 - выход): ");
                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        // TODO: Студент 1: Добавить вызов функции CalculateSteps()
                        CalculateSteps();
                        break;
                    case "2":
                        CalculateWater();
                        break;

                    case "3":
                        // TODO: Студент 3: Добавить вызов функции CalculatePages()
                        Console.WriteLine("Функция прочитанных страниц пока не реализована.");
                        break;
                    case "4":
                        // TODO: Студент 4: Добавить вызов функции CalculateCalories()
                        Console.WriteLine("Функция подсчёта калорий пока не реализована.");
                        break;
                    case "5":
                        CalculateMeditation();
                        break;
                    case "6":
                        // TODO: Студент 6: Добавить вызов функции CalculateSquats()
                        Console.WriteLine("Функция приседаний пока не реализована.");
                        break;
                    case "7":
                        // TODO: Студент 7: Добавить вызов функции CalculateWorkoutCalories()
                        Console.WriteLine("Функция калорий тренировки пока не реализована.");
                        break;
                    case "8":
                        // TODO: Студент 8: Добавить вызов функции CalculateSleep()
                        CalculateSleep();
                        break;
                    case "9":
                        // TODO: Студент 9: Добавить вызов функции CalculateBMI()
                        CalculateBMI();
                        break;
                    case "10":
                        // TODO: Студент 10: Добавить вызов функции CalculateHeartRate()
                        Console.WriteLine("Функция пульса и зон пока не реализована.");
                        break;
                    case "11":
                        // TODO: Студент 11: Добавить вызов функции CalculateMacros()
                        Console.WriteLine("Функция баланса БЖУ пока не реализована.");
                        break;
                    case "12":
                        // TODO: Студент 12: Добавить вызов функции CalculateScreenTime()
                        Console.WriteLine("Функция времени за экраном пока не реализована.");
                        break;
                    case "13":
                        // TODO: Студент 13: Добавить вызов функции CalculateFloors()
                        CalculateFloors();
                        break;
                    case "14":
                        // TODO: Студент 14: Добавить вызов функции CalculateStretch()
                        CalculateStretch();
                        break;
                    case "15":
                        // TODO: Студент 15: Добавить вызов функции CalculateMood()
                        CalculateMood();
                        break;
                    case "0":
                        running = false;
                        Console.WriteLine("До свидания!");
                        break;
                    default:
                        Console.WriteLine("Неверный пункт меню. Попробуйте снова.");
                        break;
                }

                if (running)
                {
                    Console.WriteLine();
                    Console.WriteLine("Нажмите Enter, чтобы вернуться в меню...");
                    Console.ReadLine();
                    Console.Clear();
                }
            }
        }

        static void PrintMenu()
        {
            Console.WriteLine("============================================");
            Console.WriteLine("   КАЛЬКУЛЯТОР ПОЛЕЗНЫХ ПРИВЫЧЕК");
            Console.WriteLine("============================================");
            Console.WriteLine(" 1. Подсчёт шагов");
            Console.WriteLine(" 2. Подсчёт выпитой воды");
            Console.WriteLine(" 3. Прочитанные страницы");
            Console.WriteLine(" 4. Подсчёт калорий в блюде");
            Console.WriteLine(" 5. Минуты медитации");
            Console.WriteLine(" 6. Приседания");
            Console.WriteLine(" 7. Калории тренировки");
            Console.WriteLine(" 8. Качество сна");
            Console.WriteLine(" 9. Калькулятор ИМТ");
            Console.WriteLine("10. Пульс и зоны");
            Console.WriteLine("11. Баланс БЖУ");
            Console.WriteLine("12. Время за экраном");
            Console.WriteLine("13. Пройденные этажи");
            Console.WriteLine("14. Растяжка и разминка");
            Console.WriteLine("15. Уровень настроения");
            Console.WriteLine(" 0. Выход");
            Console.WriteLine("============================================");
        }

        // ============================================================
        // МЕТОДЫ СТУДЕНТОВ (ДОБАВЛЯЙТЕ СВОЙ МЕТОД ЗДЕСЬ)
        // ============================================================
        //
        // СТУДЕНТ 1: Добавьте сюда метод CalculateSteps()
        static void CalculateSteps()
{
    Console.Write("Введите количество шагов за сегодня: ");
    int steps = int.Parse(Console.ReadLine());
    double kilometers = steps * 0.75 / 1000;
    double calories = steps * 0.04;
    Console.WriteLine($"\nРезультаты:");
    Console.WriteLine($"Пройдено: {kilometers:F2} км");
    Console.WriteLine($"Сожжено: {calories:F0} ккал");
    Console.Write("\nРекомендация: ");
    if (steps < 5000)
        Console.WriteLine("Мало двигаетесь! Постарайтесь проходить минимум 5000 шагов.");
    else if (steps < 10000)
        Console.WriteLine("Хороший результат! Но до нормы 10000 шагов ещё немного.");
    else
        Console.WriteLine("Отлично! Вы выполнили норму шагов!");
}

        // СТУДЕНТ 2: Добавьте сюда метод CalculateWater()
        
        static void CalculateWater()
{
    Console.Write("Сколько стаканов воды (250 мл) вы выпили сегодня? ");
    int glasses = int.Parse(Console.ReadLine());
    double liters = glasses * 0.25;
    double norm = 2.0;
    double percent = (liters / norm) * 100;
    Console.WriteLine($"\nРезультаты:");
    Console.WriteLine($"Выпито: {liters:F1} литров");
    Console.WriteLine($"Выполнено: {percent:F0}% от нормы (2 литра)");
    Console.Write("\nРекомендация: ");
    if (liters < 1.0)
        Console.WriteLine("Пейте больше воды! Это важно для здоровья.");
    else if (liters < 2.0)
        Console.WriteLine("Хорошо, но до нормы ещё немного. Выпейте ещё стакан!");
    else
        Console.WriteLine("Отлично! Вы поддерживаете водный баланс!");
}


        // СТУДЕНТ 3: Добавьте сюда метод CalculatePages()
        //
        // СТУДЕНТ 4: Добавьте сюда метод CalculateCalories()
        //
        // СТУДЕНТ 5: Добавьте сюда метод CalculateMeditation()
        static void CalculateMeditation()
        {
    Console.Write("Сколько минут вы медитировали сегодня? ");
    int minutes = int.Parse(Console.ReadLine());
    int norm = 10;
    double stressReduction = Math.Min(minutes * 10, 100);
    Console.WriteLine($"\nРезультаты:");
    Console.WriteLine($"Время медитации: {minutes} минут");
    Console.WriteLine($"Снижение уровня стресса: {stressReduction:F0}%");
    if (minutes >= norm)
        Console.WriteLine($"Отлично! Вы выполнили норму ({norm} минут)!");
    else
        Console.WriteLine($"До нормы осталось {norm - minutes} минут.");
    Console.Write("\nМотивация: ");
    if (minutes < 5)
        Console.WriteLine("Начните с 5 минут в день. Это уже принесёт пользу!");
    else if (minutes < 10)
        Console.WriteLine("Хороший старт! Добавьте ещё немного для полной нормы.");
    else
        Console.WriteLine("Великолепно! Регулярная медитация улучшает качество жизни!");
}

        //
        // СТУДЕНТ 6: Добавьте сюда метод CalculateSquats()
        //
        // СТУДЕНТ 7: Добавьте сюда метод CalculateWorkoutCalories()
        //
        // СТУДЕНТ 8: Добавьте сюда метод CalculateSleep()
        static void CalculateSleep()
{
    Console.Write("Сколько часов вы спали вчера? ");
    int hours = int.Parse(Console.ReadLine());
    int normMin = 7;
    int normMax = 9;
    Console.WriteLine($"\nРезультаты:");
    Console.WriteLine($"Сон: {hours} ч");
    Console.WriteLine($"Норма: {normMin}–{normMax} ч");
    Console.Write("\nРекомендация: ");
    if (hours < normMin)
        Console.WriteLine($"Вы недосыпаете {normMin - hours} ч. Хронический недосып снижает концентрацию и иммунитет.");
    else if (hours > normMax)
        Console.WriteLine($"Вы пересыпаете {hours - normMax} ч. Избыток сна тоже вреден — попробуйте режим.");
    else
        Console.WriteLine("Отличный сон! Вы в пределах нормы. Так держать!");
}

        // СТУДЕНТ 9: Добавьте сюда метод CalculateBMI()
        static void CalculateBMI()
{
    Console.Write("Введите ваш вес (кг): ");
    double weight = double.Parse(Console.ReadLine());
    Console.Write("Введите ваш рост (см): ");
    double height = double.Parse(Console.ReadLine());
    double heightM = height / 100.0;
    double bmi = weight / (heightM * heightM);
    string category;
    if (bmi < 18.5)
        category = "Дефицит массы тела";
    else if (bmi < 25)
        category = "Норма";
    else if (bmi < 30)
        category = "Избыточный вес";
    else
        category = "Ожирение";
    Console.WriteLine($"\nРезультаты:");
    Console.WriteLine($"ИМТ: {bmi:F1}");
    Console.WriteLine($"Категория: {category}");
    Console.Write("\nРекомендация: ");
    if (bmi < 18.5)
        Console.WriteLine("Обратите внимание на питание. Рекомендована консультация врача.");
    else if (bmi < 25)
        Console.WriteLine("Ваш вес в норме. Продолжайте поддерживать здоровый образ жизни!");
    else if (bmi < 30)
        Console.WriteLine("Рекомендуется больше физической активности и контроль питания.");
    else
        Console.WriteLine("Обратитесь к врачу для составления плана снижения веса.");
}

        // СТУДЕНТ 10: Добавьте сюда метод CalculateHeartRate()
        //
        // СТУДЕНТ 11: Добавьте сюда метод CalculateMacros()
        //
        // СТУДЕНТ 12: Добавьте сюда метод CalculateScreenTime()
        //
        // СТУДЕНТ 13: Добавьте сюда метод CalculateFloors()
        static void CalculateFloors()
{
    Console.Write("Сколько этажей вы прошли сегодня по лестнице? ");
    int floors = int.Parse(Console.ReadLine());
    int stepsPerFloor = 20;
    int totalSteps = floors * stepsPerFloor;
    double calories = totalSteps * 0.1;
    Console.WriteLine($"\nРезультаты:");
    Console.WriteLine($"Пройдено: {floors} этажей");
    Console.WriteLine($"Ступеней: {totalSteps}");
    Console.WriteLine($"Сожжено: {calories:F0} ккал");
    Console.Write("\nРекомендация: ");
    if (floors < 5)
        Console.WriteLine("Мало! Старайтесь пользоваться лестницей вместо лифта.");
    else if (floors < 15)
        Console.WriteLine("Хороший результат! Лестница — отличная кардионагрузка.");
    else
        Console.WriteLine("Отлично! Вы серьёзно нагружаете ноги и сердце. Так держать!");
}

        // СТУДЕНТ 14: Добавьте сюда метод CalculateStretch()
        static void CalculateStretch()
{
    Console.Write("Сколько минут вы делали растяжку/разминку сегодня? ");
    int minutes = int.Parse(Console.ReadLine());
    int norm = 10;
    double progress = (double)minutes / norm * 100;
    Console.WriteLine($"\nРезультаты:");
    Console.WriteLine($"Растяжка: {minutes} мин");
    Console.WriteLine($"Норма: {norm} мин");
    Console.WriteLine($"Выполнено: {progress:F0}% от нормы");
    Console.Write("\nРекомендация: ");
    if (minutes == 0)
        Console.WriteLine("Вы не растягивались. Начните с 5 минут утром — это разбудит тело.");
    else if (minutes < norm)
        Console.WriteLine("Хорошее начало! Добавьте ещё пару упражнений до нормы.");
    else
        Console.WriteLine("Отлично! Регулярная растяжка снижает риск травм и улучшает осанку.");
}

        // СТУДЕНТ 15: Добавьте сюда метод CalculateMood()
        static void CalculateMood()
{
    Console.Write("Оцените ваше настроение сегодня (от 1 до 10): ");
    int mood = int.Parse(Console.ReadLine());
    Console.WriteLine($"\nРезультаты:");
    Console.WriteLine($"Настроение: {mood}/10");
    Console.Write("\nРекомендация: ");
    if (mood <= 3)
        Console.WriteLine("Похоже, день был трудным. Попробуйте прогулку, музыку или разговор с близким человеком.");
    else if (mood <= 6)
        Console.WriteLine("Неплохо! Немного физической активности или любимое хобби поднимут настроение.");
    else if (mood <= 8)
        Console.WriteLine("Хорошее настроение! Запомните, что ему способствовало, и повторяйте это.");
    else
        Console.WriteLine("Прекрасно! Вы на волне! Поделитесь позитивом с окружающими.");
}

        // ============================================================
    }
}