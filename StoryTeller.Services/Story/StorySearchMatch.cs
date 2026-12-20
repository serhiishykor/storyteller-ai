namespace StoryTeller.Services.Story;

public sealed record StorySearchMatch(Guid Id, string Name, string Description, DateTime CreatedAtUtc, string Match, double Score = 0);
