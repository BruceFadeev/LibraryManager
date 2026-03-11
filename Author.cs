using System;

public class Author
{
    public int Id { get; set; }
    public string FullName { get; set; }
    public string Country { get; set; }

    public void ShowInfo()
    {
        Console.WriteLine($"[Автор {Id}]: {FullName}, страна: {Country}");
    }
}
