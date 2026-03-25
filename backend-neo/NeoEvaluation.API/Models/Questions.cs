namespace NeoEvaluation.API.Models
{
public class Question
{
    public int Id { get; set; }
    public string Text { get; set; }
    public string Theme { get; set; }
    public string Difficulty { get; set; }
    public int Duration { get; set; }
    public int Usage { get; set; }
}
}