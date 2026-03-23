# C# Fundamentals – Car Class Exercise 🚗

## 📌 Overview
This project is part of my C# learning journey.  
It focuses on building a clean and robust class with proper validation and error handling.

The goal was to practice:
- Object-Oriented Programming (OOP)
- Exception handling
- Writing clean, readable, and maintainable code

---

## 🧱 Features

### Car Class
- Properties:
  - `Brand` (string)
  - `Fuel` (double)

- Constructor:
  - Validates input
  - Prevents invalid state (e.g. negative fuel, empty brand)

- Methods:
  - `Drive(double amount)`
    - Reduces fuel
    - Throws exception if not enough fuel
  - `Refuel(double amount)`
    - Increases fuel
    - Validates input

- `ToString()` override:
  - Provides a clean string representation of the object

---

## 🧠 Key Concepts Practiced

- Input validation using exceptions:
  - `ArgumentException`
  - `ArgumentOutOfRangeException`
  - `InvalidOperationException`

- Encapsulation:
  - Properties use `private set` to protect internal state

- Defensive programming:
  - Preventing invalid object states

---

## 🧪 Example Usage

```csharp
Car car = new Car("BMW", 50);

car.Drive(20);
Console.WriteLine(car);

car.Refuel(10);
Console.WriteLine(car);
