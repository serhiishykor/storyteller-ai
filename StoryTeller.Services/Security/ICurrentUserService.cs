namespace StoryTeller.Services.Security;

public interface ICurrentUserService
{
    Guid UserId { get; }

    void SetUserId(Guid userId);
}
