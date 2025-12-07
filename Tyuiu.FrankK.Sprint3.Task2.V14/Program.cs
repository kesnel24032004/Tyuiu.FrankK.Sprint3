using Tyuiu.FrankK.Sprint3.Task2.V14.Lib;

Console.Title = "Спринт #3 | Выполнил: Анафак Тсанг Франк Кеснель | АСОиУб-25-1";
Console.WriteLine("***************************************************************************");
Console.WriteLine("* Спринт #3                                                               *");
Console.WriteLine("* Тема: Оператор цикла do...while                                         *");
Console.WriteLine("* Задание #2                                                              *");
Console.WriteLine("* Вариант #14                                                             *");
Console.WriteLine("* Выполнил: Анафак Тсанг Франк Кеснель | АСОиУб-25-1                      *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* УСЛОВИЕ:                                                                *");
Console.WriteLine("* Написать программу используя цикл do...while, которая вычисляет         *");
Console.WriteLine("* произведение ряда по формуле, при x = 5:                                *");
Console.WriteLine("*     6                                                                   *");
Console.WriteLine("* P = ∏ (x / k)^3                                                         *");
Console.WriteLine("*    k=1                                                                  *");
Console.WriteLine("*                                                                         *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
Console.WriteLine("***************************************************************************");

int x = 5;
int startValue = 1;
int stopValue = 6;

Console.WriteLine($"x = {x}");
Console.WriteLine($"Начальное значение k = {startValue}");
Console.WriteLine($"Конечное значение k = {stopValue}");

Console.WriteLine("***************************************************************************");
Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
Console.WriteLine("***************************************************************************");

DataService ds = new DataService();
double result = ds.GetMultiplySeries(x, startValue, stopValue);

Console.WriteLine($"Произведение ряда = {result}");

Console.ReadLine();