using System;


class Program
    {
        static bool isExit = false;

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            
            while (!isExit)
            {
                ShowMenu();
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        PlayGuessGame();
                        break;
                    case "2":
                        ShowAuthorInfo();
                        break;
                    case "3":
                        RunSortingTask();
                        break;
                    case "4":
                        HandleExit();
                        break;
                    default:
                        Console.WriteLine("Ошибка: Неверный пункт меню. Попробуйте снова.");
                        break;
                }
                
                if (!isExit)
                {
                    Console.WriteLine("\nНажмите Enter для возврата в меню...");
                    Console.ReadLine();
                    Console.Clear();
                }
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine("=== Главное Меню ===");
            Console.WriteLine("1. Отгадай ответ");
            Console.WriteLine("2. Об авторе");
            Console.WriteLine("3. Сортировка массива");
            Console.WriteLine("4. Выход");
            Console.Write("Выберите действие: ");
        }

        static void HandleExit()
        {
            Console.Write("Вы действительно хотите выйти? (д/н): ");
            string answer = Console.ReadLine().ToLower();
            
            bool validInput = false;
            while (!validInput)
            {
                if (answer == "д")
                {
                    isExit = true;
                    validInput = true;
                }
                else if (answer == "н")
                {
                    validInput = true;
                    Console.WriteLine("Остаемся.");
                }
                else
                {
                    Console.Write("Ошибка ввода. Введите 'д' или 'н': ");
                    answer = Console.ReadLine().ToLower();
                }
            }
        }

        static void ShowAuthorInfo()
        {
            Console.WriteLine("\n--- Информация об авторе ---");
            Console.WriteLine("ФИО: Суслов Даниил Геннадиевич");
            Console.WriteLine("Группа: 6105-090301D");
            Console.WriteLine("--------------------------");
        }

        static void PlayGuessGame()
        {
            Console.WriteLine("\n=== Игра 'Отгадай ответ' ===");
            
            double a = ReadDouble("Введите значение a: ");
            double b = ReadDouble("Введите значение b: ");

            if (b == 0) 
            {
                 Console.WriteLine("Ошибка: b не может быть равно 0 для данной функции.");
                 return;
            }

            double correctAnswer = CalculateFunction(a, b);
            double roundedCorrect = Math.Round(correctAnswer, 2);

            Console.WriteLine($"Функция вычислена. Попробуйте угадать результат (округленный до 2 знаков).");
            
            bool won = PlayGuessingRound(roundedCorrect);

            if (won)
            {
                Console.WriteLine("Поздравляем! Вы выиграли!");
            }
            else
            {
                Console.WriteLine($"Вы проиграли. Правильный ответ был: {roundedCorrect}");
            }
        }

        static double CalculateFunction(double a, double b)
        {
            return (a * a + b) / 2.0; 
        }

        static bool PlayGuessingRound(double correctAnswer)
        {
            int attemptsLeft = 3;
            bool isWin = false;

            while (attemptsLeft > 0 && !isWin)
            {
                Console.WriteLine($"У вас осталось попыток: {attemptsLeft}");
                double userGuess = ReadDouble("Ваш предполагаемый ответ: ");
                double roundedGuess = Math.Round(userGuess, 2);

                if (roundedGuess == correctAnswer)
                {
                    isWin = true;
                }
                else
                {
                    attemptsLeft--;
                    if (attemptsLeft > 0)
                    {
                        Console.WriteLine("Неверно. Попробуйте еще раз.");
                    }
                }
            }
            return isWin;
        }

        static void RunSortingTask()
        {
            Console.WriteLine("\n=== Сортировка массива ===");
            Console.WriteLine("Алгоритмы: Гномья сортировка и Сортировка перемешиванием");

            int size = ReadArraySize();
            int[] originalArray = CreateAndFillArray(size);

            Console.WriteLine("\nИсходный массив:");
            PrintArray(originalArray);

            int[] arrayForGnome = (int[])originalArray.Clone();
            int[] arrayForCocktail = (int[])originalArray.Clone();

            Console.WriteLine("\nЗапуск Гномьей сортировки...");
            var timerGnome = System.Diagnostics.Stopwatch.StartNew();
            GnomeSort(arrayForGnome);
            timerGnome.Stop();
            
            Console.WriteLine("Отсортированный массив (Гномья):");
            PrintArray(arrayForGnome);
            Console.WriteLine($"Время выполнения (Гномья): {timerGnome.ElapsedMilliseconds} мс");

            Console.WriteLine("\nЗапуск Сортировки перемешиванием...");
            var timerCocktail = System.Diagnostics.Stopwatch.StartNew();
            CocktailSort(arrayForCocktail);
            timerCocktail.Stop();

            Console.WriteLine("Отсортированный массив (Перемешиванием):");
            PrintArray(arrayForCocktail);
            Console.WriteLine($"Время выполнения (Перемешиванием): {timerCocktail.ElapsedMilliseconds} мс");
        }

        static void GnomeSort(int[] arr)
        {
            int index = 0;
            while (index < arr.Length)
            {
                if (index == 0)
                {
                    index++;
                }
                
                if (arr[index] >= arr[index - 1])
                {
                    index++;
                }
                else
                {
                    int temp = arr[index];
                    arr[index] = arr[index - 1];
                    arr[index - 1] = temp;
                    index--;
                }
            }
        }

        static void CocktailSort(int[] arr)
        {
            bool swapped = true;
            int start = 0;
            int end = arr.Length - 1;

            while (swapped)
            {
                swapped = false;
                
                for (int i = start; i < end; i++)
                {
                    if (arr[i] > arr[i + 1])
                    {
                        int temp = arr[i];
                        arr[i] = arr[i + 1];
                        arr[i + 1] = temp;
                        swapped = true;
                    }
                }

                if (!swapped) 
                {
                     swapped = false;
                }
                else 
                {
                    end--;

                    for (int i = end; i >= start; i--)
                    {
                        if (arr[i] > arr[i + 1])
                        {
                            int temp = arr[i];
                            arr[i] = arr[i + 1];
                            arr[i + 1] = temp;
                            swapped = true;
                        }
                    }
                    
                    start++;
                }
            }
        }

        static int ReadArraySize()
        {
            int size = 0;
            bool isValid = false;
            while (!isValid)
            {
                Console.Write("Введите размер массива целое число > 0: ");
                string input = Console.ReadLine();
                if (int.TryParse(input, out size) && size > 0)
                {
                    isValid = true;
                }
                else
                {
                    Console.WriteLine("Ошибка: Введите корректное положительное целое число.");
                }
            }
            return size;
        }

        static int[] CreateAndFillArray(int size)
        {
            int[] arr = new int[size];
            Random rand = new Random();
            for (int i = 0; i < size; i++)
            {
                arr[i] = rand.Next(-100, 100);
            }
            return arr;
        }

        static void PrintArray(int[] arr)
        {
            if (arr.Length > 10)
            {
                Console.WriteLine("Массивы не могут быть выведены на экран, так как длина массива больше 10.");
                Console.WriteLine($"(Первые 10 элементов: {string.Join(", ", arr.Take(10))}...)");
            }
            else
            {
                Console.WriteLine("[ " + string.Join(", ", arr) + " ]");
            }
        }

        static double ReadDouble(string prompt)
        {
            double result = 0;
            bool isValid = false;
            while (!isValid)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (double.TryParse(input, out result))
                {
                    isValid = true;
                }
                else
                {
                    Console.WriteLine("Ошибка: Введено некорректное число.");
                }
            }
            return result;
        }
    }