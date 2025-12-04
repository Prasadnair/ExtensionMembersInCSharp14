// See https://aka.ms/new-console-template for more information
using dotNet10ExtensionMethod;

Console.WriteLine("Extension Memebers in C# 14");

string text = "Hello, welcome to the world of C# 14 extension members.";

int wordCount = text.WordCount;

Console.WriteLine($"{text}");
Console.WriteLine("Word Count: " + wordCount);

var emp = Employee.Create("John", "Doe", new DateOnly(1986, 2, 28));

Console.WriteLine($"Employee Full Name: {emp.FullName}");
Console.WriteLine($"Employee Age: {emp.Age}");
Console.WriteLine($"Is Employee Adult: {emp.IsAdult}");


Console.ReadLine();
