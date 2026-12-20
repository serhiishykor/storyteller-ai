namespace StoryTeller.Services.Security;

public sealed class CurrentUserService : ICurrentUserService
{
    private Guid? userId;

    public Guid UserId => userId ?? throw new InvalidOperationException("The current user has not been initialized for this request.");

    public void SetUserId(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new ArgumentException("User ID must not be empty.", nameof(value));
        }

        if (userId.HasValue && userId.Value != value)
        {
            throw new InvalidOperationException("The current user cannot change during a request.");
        }

        userId = value;
    }
}
