namespace HarborCoffee.Models;

/// <summary>A message sent from the Visit page.</summary>
public sealed record Message(string Name, string Email, string Text);
