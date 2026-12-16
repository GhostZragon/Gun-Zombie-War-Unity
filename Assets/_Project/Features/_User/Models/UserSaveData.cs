using System;

[Serializable]
public sealed class UserSaveData
{
    public const int CURRENT_VERSION = 1;

    public int Version = CURRENT_VERSION;
    public string UserId;
    public int CompletedGames;
}
