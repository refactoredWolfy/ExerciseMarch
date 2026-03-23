using System;

public class Car
{
    public string Brand { get; private set; }
    public double Fuel { get; private set; }

    public Car(string brand, double fuel)
    {
        if (string.IsNullOrWhiteSpace(brand))
            throw new ArgumentException("Brand cannot be null or empty.", nameof(brand));

        if (fuel < 0)
            throw new ArgumentOutOfRangeException(nameof(fuel), "Fuel cannot be negative.");

        Brand = brand;
        Fuel = fuel;
    }

    public void Drive(double amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Drive amount must be greater than 0.");

        if (amount > Fuel)
            throw new InvalidOperationException("Not enough fuel to drive the requested distance.");

        Fuel -= amount;
    }

    public void Refuel(double amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Refuel amount must be greater than 0.");

        Fuel += amount;
    }

    public override string ToString()
    {
        return $"{Brand} - Fuel: {Fuel:F2}";
    }
}