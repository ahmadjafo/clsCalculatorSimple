Calculator Class Project

Description:
This project is a C# Console Application that contains a class representing a simple calculator.
The calculator supports the following basic operations:
- Addition
- Subtraction
- Multiplication
- Division
- Get the current result
- Clear the result

How to Use:
1. Create an instance of the Calculator class.
2. Call the methods for arithmetic operations (Add, Subtract, Multiply, Divide).
3. Use GetResult() to retrieve the current result.
4. Use Clear() to reset the result back to zero.

Project Goals:
- Practice creating and using classes in C#.
- Apply object-oriented programming (OOP) principles.
- Learn how to manage internal state within an object.

Requirements:
- Visual Studio or any C# compatible IDE.
- .NET SDK installed on your machine.

Example:
Calculator calc = new Calculator();
calc.Add(10);
calc.Subtract(3);
calc.Multiply(2);
Console.WriteLine(calc.GetResult()); // Output: 14
calc.Clear();
