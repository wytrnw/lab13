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
