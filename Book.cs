using System;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; }
    public int AuthorId { get; set; }
    public int CategoryId { get; set; }
    public int Year { get; set; }
    public int Quantity { get; set; }

    public void ShowInfo()
    {
        Console.WriteLine($"[Книга {Id}]: '{Title}', автор ID: {AuthorId}, категория ID: {CategoryId}, {Year} г., экз.: {Quantity}");
    }
}
