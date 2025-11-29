namespace Cinema.Model.Entities;

public class Movie
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Director { get; set; } = string.Empty;
    public int Length { get; set; }
    public string Description { get; set; } = string.Empty;
}