using System;

class Program
{
    static void Main()
    {
        while (true)
        {
            int baseNum;
            string s1;
            string s2;
            string op;

            while (true)
            {
                Console.Write("Укажите исходную систему счисления (2-16): ");
                string inputBase = Console.ReadLine();
                if (!int.TryParse(inputBase, out baseNum) || baseNum < 2 || baseNum > 16)
                {
                    Console.WriteLine("[Ошибка]: Введите целое число от 2 до 16\n");
                    continue;
                }

                Console.Write("Укажите первое число: ");
                s1 = Console.ReadLine();
                if (!IsValidNumber(s1, baseNum))
                {
                    Console.WriteLine("[Ошибка]: Некорректное число для системы счисления " + baseNum + "\n");
                    continue;
                }

                Console.Write("Укажите второе число: ");
                s2 = Console.ReadLine();
                if (!IsValidNumber(s2, baseNum))
                {
                    Console.WriteLine("[Ошибка]: Некорректное число для системы счисления " + baseNum + "\n");
                    continue;
                }

                Console.Write("Укажите арифметическую операцию (+, -, *, /): ");
                op = Console.ReadLine();
                if (op != "+" && op != "-" && op != "*" && op != "/")
                {
                    Console.WriteLine("[Ошибка]: Недопустимая операция\n");
                    continue;
                }
                break;
            }

            // Перевод в десятичную
            int a = ToDecimal(s1, baseNum);
            int b = ToDecimal(s2, baseNum);

            // операции
            int result = 0;
            bool divByZero = false;
            switch (op)
            {
                case "+": result = a + b; break;
                case "-": result = a - b; break;
                case "*": result = a * b; break;
                case "/":
                    if (b == 0)
                        divByZero = true;
                    else
                        result = a / b;
                    break;
            }

            if (divByZero)
            {
                Console.WriteLine("[Ошибка]: Деление на ноль\n");
            }
            else
            {
                // Прямой код результата
                int absResult = Math.Abs(result);
                string binary = "";
                if (absResult == 0)
                    binary = "0";
                else
                {
                    int t = absResult;
                    while (t > 0)
                    {
                        binary = (t % 2) + binary;
                        t = t / 2;
                    }
                }

                int bits;
                if (binary.Length <= 3) bits = 4;
                else if (binary.Length <= 7) bits = 8;
                else if (binary.Length <= 15) bits = 16;
                else bits = 32;

                binary = binary.PadLeft(bits - 1, '0');
                string directCode = (result < 0 ? "1" : "0") + binary;
                Console.WriteLine("Прямой код: " + directCode);

                // Результат в исходной системе счисления
                int tmp = Math.Abs(result);
                string res = "";
                if (tmp == 0)
                    res = "0";
                else
                {
                    string signs = "0123456789ABCDEF";
                    while (tmp > 0)
                    {
                        int remains = tmp % baseNum;
                        res = signs[remains] + res;
                        tmp = tmp / baseNum;
                    }
                }
                if (result < 0)
                    res = "-" + res;
                Console.WriteLine("Результат в исходной системе счисления: " + res);
            }

            Console.Write("\nПродолжить (да/нет): ");
            string answer = Console.ReadLine();
            if (answer.ToLower() == "нет")
                break;
        }
    }

    static bool IsValidNumber(string n, int baseNum)
    {
        if (string.IsNullOrEmpty(n))
            return false;
        string digits = n;
        if (n.StartsWith("-"))
            digits = n.Substring(1);
        if (digits.Length == 0)
            return false;
        foreach (char c in digits)
        {
            int digitValue;
            if (char.IsDigit(c))
                digitValue = c - '0';
            else if (char.IsLetter(c))
                digitValue = char.ToUpper(c) - 'A' + 10;
            else
                return false;
            if (digitValue >= baseNum)
                return false;
        }
        return true;
    }

    static int ToDecimal(string n, int baseNum)
    {
        bool negative = n.StartsWith("-");
        string digits = negative ? n.Substring(1) : n;
        int value = 0;
        foreach (char c in digits)
        {
            int digitValue;
            if (char.IsDigit(c))
                digitValue = c - '0';
            else
                digitValue = char.ToUpper(c) - 'A' + 10;
            value = value * baseNum + digitValue;
        }
        return negative ? -value : value;
    }
}