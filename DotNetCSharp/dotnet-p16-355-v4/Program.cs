// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

//Using declaration (C# 8.0 onwards)
using FileStream fs = new FileStream(
    "test.txt", FileMode.OpenOrCreate);

byte[] buffer = System.Text.Encoding.UTF8.GetBytes("Hi All this is using Directive");
fs.WriteAsync(buffer, 0, buffer.Length).GetAwaiter().GetResult();

Console.WriteLine("Successfully Wrote");