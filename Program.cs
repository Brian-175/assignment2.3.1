using System.IO;
using System;
using System.Runtime.CompilerServices;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter name:");
        string? name = Console.ReadLine();
        Console.WriteLine("Enter age:");
        int age = Convert.ToInt32(Console.ReadLine());
        string filePath = "myFile.txt";
        File.WriteAllText(filePath, $"Name: {name}\nAge: {age}");

        string fileContent = File.ReadAllText(filePath);
        Console.WriteLine(fileContent);
        Console.WriteLine("Append more text:");
        using (StreamWriter sw = new StreamWriter(filePath, true))
        {
            string? append = Console.ReadLine();
            sw.WriteLine($"\n{append}");
            sw.Close();
        }
        string appendContent = File.ReadAllText(filePath);
        Console.WriteLine(appendContent);
    }
}
