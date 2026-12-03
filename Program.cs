Console.WriteLine("Шаг 1");
PrintHeader();
PrintHeader();
Console.WriteLine("Основная часть");
PrintFooter();

void PrintHeader(){
    Console.WriteLine("^_^");
    Console.WriteLine("лабораторная работа №13");
    Console.WriteLine("0_0");
    Console.WriteLine("дата формирование отчета: 17.07.2027");
}

void PrintFooter(){
    Console.WriteLine(">_<");
    Console.WriteLine("  конец программы");
    Console.WriteLine("X_X");
}


Console.WriteLine("Шаг 2");
void PrintStudentCard(string name, int age, string group)
{
    Console.WriteLine($"Студент: {name}, возраст: {age}, группа: {group}");
}

PrintStudentCard("Егор", 18, "ИСП-525");
PrintStudentCard("Валерия", 17, "ИСП-676");


Console.WriteLine("Шаг 3");
double CalculateScholarship(double baseAmount, double bonusPercent){
    return baseAmount + baseAmount * bonusPercent / 100;
}
bool IsEligibleForBonus(double averageGrade){
    return averageGrade >= 4.5;
} 
double averageGrade = 4.7;

if(IsEligibleForBonus(averageGrade)){
    double result = CalculateScholarship(2000, 15); 
    Console.WriteLine($"Стипендия с надбавкой: {result}");
}else{
    double result = CalculateScholarship(2000, 0); 
    Console.WriteLine($"Стипендия без надбавки: {result}");}



Console.WriteLine("Шаг 4");
double CalculateAverageGrade(int[] grades){
    int sum = 0;
    foreach (int grade in grades)
    {
        sum += grade;
    }
    return (double)sum / grades.Length;
}
int CountFives(int[] grades){
    int count = 0;
    foreach (int grade in grades)
    {
        if (grade == 5)
        {
            count++;
        }
    }
    return count;
}
int[] grades = { 4, 5, 3, 5, 4 };
double average = CalculateAverageGrade(grades);
int fivesCount = CountFives(grades);

Console.WriteLine($"Средний балл: {average}");
Console.WriteLine($"Количество пятёрок: {fivesCount}");



// class Program {
//     static void Main(){
//         Console.WriteLine(Add(2, 3));
//         Console.WriteLine(Add(2.5, 3.5));
//         Console.WriteLine(Add(2, 3, 4));
//     }
//     static int Add(int a, int b){
//         return a + b;
//     }
//     static double Add(double a, double b){
//         return a + b;
//     }
//     static int Add(int a, int b, int c){
//         return a + b + c;
//     }
// }

Console.WriteLine("самостоятельное задание Б");
PrintPerson("Иван", 25);
PrintPerson("Мария", 30);
PrintPerson("Пётр", 19);

void PrintPerson(string name, int age){
    Console.WriteLine($"Имя: {name}, возраст: {age}");
}
Console.WriteLine("Самостоятельное задание В");
int number = 7;
if (IsEven(number)){
    Console.WriteLine($"{number} - чётное");
}else {
    Console.WriteLine($"{number} - нечётное");
}
bool IsEven(int number){
    return number % 2 == 0;
}



Console.Write("Введите свою фамилию: ");
string surname = Console.ReadLine()!.Trim();
if (string.IsNullOrEmpty(surname)) {
Console.WriteLine("Фамилия не введена. Завершение работы.");
return;
}
Random rnd = new(surname.GetHashCode() + DateTime.Now.DayOfYear);
var assigned = Enumerable.Range(1, 10)
.OrderBy(_ => rnd.Next())
.Take(2)
.OrderBy(x => x)
.ToList();
Console.WriteLine($"Задачи: №{assigned[0]} и №{assigned[1]}");


Console.WriteLine("вариант 7");
int FindMin(int[] numbers){
    int min = numbers[0];
    foreach (int n in numbers){
        if (n < min){
            min = n;
        }
    }
    return min;
}
int[] array = {5, 12, 3, 19, 7};
Console.WriteLine($"Минимум:{FindMin(array)}");

Console.WriteLine("вариант 9");
bool ContainsValue(int[] numbers, int target) {
    foreach (int number in numbers) {
        if (number == target) {
            return true;
        }
    }
    return false;
}

int[] values = { 1042, 1058, 1071, 1093, 1105 };

Console.Write("Введите число: ");
int target = int.Parse(Console.ReadLine()!);

if (ContainsValue(values, target)) {
    Console.WriteLine("Найдено");
} else {
    Console.WriteLine("Не найдено");
}
