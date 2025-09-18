class Car
{ 
    public string Brand;
    public string Color;
    public int MaxSpeed;

    public void ShowInfo()
    {
        Console.WriteLine($"Brand: {Brand}, Color: {Color}, MaxSpeed: {MaxSpeed} km/h"); // Formatted output
    }

    public void Drive()
    {
        Console.WriteLine($"The car is driving..."); // Customized message
    }
}

class Program 
{
    static void Main()
    { 
        Car car1 = new Car();
        car1.Brand = "Mercedes";
        car1.Color = "Red";
        car1.MaxSpeed = 280;

        Car car2 = new Car();
        car2.Brand = "BMW";
        car2.Color = "Black";
        car2.MaxSpeed = 290;

        car1.ShowInfo();
        car1.Drive();

        car2.ShowInfo();
        car2.Drive();
    }
}
