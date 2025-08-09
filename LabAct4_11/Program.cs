using System;
using System.Collections.Generic;

class Activity11
{
    static void Main()
    {
        List<string> names = new List<string>();
        List<float> salaries = new List<float>();

        Console.Write("Enter number of employees: ");
        int count = int.Parse(Console.ReadLine());

        for (int i = 0; i < count; i++)
        {
            Console.Write($"Enter name of employee #{i + 1}: ");
            names.Add(Console.ReadLine());

            Console.Write($"Enter salary of {names[i]}: ");
            salaries.Add(float.Parse(Console.ReadLine()));
        }

        for (int i = 0; i < salaries.Count; i++)
        {
            if (salaries[i] < 15000)
                salaries[i] *= 1.05f;
            else if (salaries[i] >= 15000 && salaries[i] <= 30000)
                salaries[i] *= 1.03f;
        }

        Console.WriteLine("\nEmployees earning above 25,000 after adjustment:");
        for (int i = 0; i < names.Count; i++)
        {
            if (salaries[i] > 25000)
                Console.WriteLine($"{names[i]} - {salaries[i]:0.00}");
        }
    }
}
