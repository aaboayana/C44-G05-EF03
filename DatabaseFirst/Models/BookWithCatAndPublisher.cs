using System.ComponentModel.DataAnnotations.Schema;

namespace DatabaseFirst.Models;

public class BookWithCatAndPublisher
{
    public string BookTitle { get; set; } = null!;
    public string PublisherName { get; set; }= null!;
    public string CategoryName { get; set; }= null!;
}