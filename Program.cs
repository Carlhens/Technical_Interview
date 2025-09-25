// See https://aka.ms/new-console-template for more information
using ConsoleApp1;

Exercice exercice = new Exercice();
Console.WriteLine($"Total is : {exercice.GetTotalAmountInCad(new DateTime(2025,9,15), new DateTime(2025, 9, 16))}");
