class Car
{
    public string model;
    private int currentSpeed;
    protected string engineType;

    public void Accelerate(int speed)
    {
        if (speed < 0)
        {
            currentSpeed = speed;
            Console.WriteLine($"Разгон до скорости - {currentSpeed}");
        }
    }
    private void CheckEngine()
    {
        Console.WriteLine("Проверка двигателя...");
    }
    protected void SetEngine(string type)
    {
        engineType = type;
    }
}
