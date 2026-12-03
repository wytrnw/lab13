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
