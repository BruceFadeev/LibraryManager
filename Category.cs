using System;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }

    public void ShowInfo()
    {
        Console.WriteLine($"[Категория {Id}]: {Name} — {Description}");
    }
}
