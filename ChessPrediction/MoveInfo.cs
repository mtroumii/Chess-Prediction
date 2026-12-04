namespace YourProject.Models;

public record MoveInfo(
    int Number,
    bool IsWhite,
    string San,
    TimeSpan ClockAfter,
    TimeSpan TimeSpent)
{
    public bool IsCapture => San.Contains('x');
    public bool IsCheck => San.EndsWith('+');
    public bool IsMate => San.EndsWith('#');
    public bool IsCastle => San.StartsWith("O-O");
    public bool IsPromotion => San.Contains('=');
}