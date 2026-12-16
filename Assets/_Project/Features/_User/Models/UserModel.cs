using System;

public sealed class UserModel
{
    public string UserId { get; }
    public int CompletedGames { get; private set; }

    public UserModel(UserSaveData data)
    {
        if (data == null)
        {
            throw new ArgumentNullException(nameof(data));
        }
        if (string.IsNullOrWhiteSpace(data.UserId) || data.CompletedGames < 0)
        {
            throw new ArgumentException("User profile contains invalid identity or progress.", nameof(data));
        }

        UserId = data.UserId;
        CompletedGames = data.CompletedGames;
    }

    public UserSaveData CreateSaveData()
    {
        return new UserSaveData
        {
            UserId = UserId,
            CompletedGames = CompletedGames
        };
    }

    internal void ApplyCompletedGames(int nextCompletedGames)
    {
        if (nextCompletedGames < CompletedGames)
        {
            throw new ArgumentOutOfRangeException(nameof(nextCompletedGames));
        }
        CompletedGames = nextCompletedGames;
    }
}
