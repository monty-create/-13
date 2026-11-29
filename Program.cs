using System;

PrintHeader();
PrintHeader();
Console.WriteLine("Основная часть программы");
PrintFooter();

Console.WriteLine();

PrintStudentCard("Егор", 18, "ИСП 252");
PrintStudentCard("Валерия", 17, "ИСП 252");

Console.WriteLine();

double stipendiya = CalculateScholarship(2000, 15);
Console.WriteLine(stipendiya);

double sredniyBall = 4.7;
double itog;
if (IsEligibleForBonus(sredniyBall) == true)
{
    itog = CalculateScholarship(2000, 15);
}
else
{
    itog = CalculateScholarship(2000, 0);
}
Console.WriteLine("Стипендия с учётом балла: " + itog);

Console.WriteLine();

int[] ocenki = { 4, 5, 3, 5, 4 };
double srednee = CalculateAverageGrade(ocenki);
int pyaterki = CountFives(ocenki);
Console.WriteLine("Средний балл: " + srednee);
Console.WriteLine("Количество пятёрок: " + pyaterki);

// задание а
Console.WriteLine();
Console.WriteLine("Задание А");
PrintDivider();
Console.WriteLine("Первый вывод");
PrintDivider();
Console.WriteLine("Второй вывод");
PrintDivider();

// задание в
Console.WriteLine();
Console.WriteLine("Задание В");
int chislo = 14;
if (IsEven(chislo) == true)
{
    Console.WriteLine("Число " + chislo + " чётное");
}
else
{
    Console.WriteLine("Число " + chislo + " нечётное");
}

int chislo2 = 7;
if (IsEven(chislo2) == true)
{
    Console.WriteLine("Число " + chislo2 + " чётное");
}
else
{
    Console.WriteLine("Число " + chislo2 + " нечётное");
}

Console.WriteLine();
Console.WriteLine("Индивидуальный вариант");

// вариант 1
Console.WriteLine("Вариант 1");
PrintSeparator();
Console.WriteLine("Первая строка");
PrintSeparator();
Console.WriteLine("Вторая строка");
PrintSeparator();
Console.WriteLine("Третья строка");

// вариант 3
Console.WriteLine();
Console.WriteLine("Вариант 3");
int test1 = 25;
int test2 = -8;
int test3 = 0;

if (IsPositive(test1) == true)
{
    Console.WriteLine(test1 + " положительное");
}
else
{
    Console.WriteLine(test1 + " не положительное");
}

if (IsPositive(test2) == true)
{
    Console.WriteLine(test2 + " положительное");
}
else
{
    Console.WriteLine(test2 + " не положительное");
}

if (IsPositive(test3) == true)
{
    Console.WriteLine(test3 + " положительное");
}
else
{
    Console.WriteLine(test3 + " не положительное");
}



void PrintHeader()
{
    Console.WriteLine("^_^");
    Console.WriteLine("Лабораторная работа №13");
    Console.WriteLine("Дата формирования отчёта");
    Console.WriteLine("0_0");
}

void PrintFooter()
{
    Console.WriteLine(">_<");
    Console.WriteLine("   Конец программы");
    Console.WriteLine("X_X");
}

void PrintStudentCard(string name, int age, string gruppa)
{
    Console.WriteLine($"Студент: {name}, возраст: {age}, группа: {gruppa}");
}

double CalculateScholarship(double baseAmount, double bonusPercent)
{
    return baseAmount + baseAmount * bonusPercent / 100;
}

bool IsEligibleForBonus(double averageGrade)
{
    if (averageGrade >= 4.5)
    {
        return true;
    }
    else
    {
        return false;
    }
}

double CalculateAverageGrade(int[] grades)
{
    int summa = 0;
    foreach (int ocenka in grades)
    {
        summa += ocenka;
    }
    return (double)summa / grades.Length;
}

int CountFives(int[] grades)
{
    int kolvo = 0;
    foreach (int g in grades)
    {
        if (g == 5)
        {
            kolvo++;
        }
    }
    return kolvo;
}

void PrintDivider()
{
    Console.WriteLine("--------------------");
}

bool IsEven(int number)
{
    if (number % 2 == 0)
    {
        return true;
    }
    else
    {
        return false;
    }
}

void PrintSeparator()
{
    Console.WriteLine("====================");
}

bool IsPositive(int number)
{
    if (number > 0)
    {
        return true;
    }
    else
    {
        return false;
    }
}
