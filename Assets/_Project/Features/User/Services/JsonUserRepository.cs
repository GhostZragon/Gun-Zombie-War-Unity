using System;
using System.IO;
using System.Text;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public sealed class JsonUserRepository : IUserRepository
{
    private readonly string savePath;
    private readonly SemaphoreSlim operationGate = new SemaphoreSlim(1, 1);

    public JsonUserRepository(string savePath)
    {
        this.savePath = Path.GetFullPath(savePath);
    }

    public async UniTask<UserSaveData> LoadAsync(CancellationToken cancellation)
    {
        await operationGate.WaitAsync(cancellation).AsUniTask();
        try
        {
            return await UniTask.RunOnThreadPool(LoadUser);
        }
        finally
        {
            operationGate.Release();
        }
    }

    public async UniTask SaveAsync(UserSaveData data, CancellationToken cancellation)
    {
        var snapshot = new UserSaveData
        {
            Version = data.Version,
            UserId = data.UserId,
            CompletedGames = data.CompletedGames
        };
        await operationGate.WaitAsync(cancellation).AsUniTask();
        try
        {
            await UniTask.RunOnThreadPool(() => WriteUser(snapshot, false, cancellation));
        }
        finally
        {
            operationGate.Release();
        }
    }

    private UserSaveData LoadUser()
    {
        string backupPath = savePath + ".bak";
        if (File.Exists(savePath))
        {
            try
            {
                return ReadUser(savePath);
            }
            catch (InvalidDataException) when (File.Exists(backupPath))
            {
                // Preserve the damaged primary while recovering the last valid save.
                UserSaveData recovered = ReadUser(backupPath);
                WriteUser(recovered, true, CancellationToken.None);
                return recovered;
            }
        }

        if (File.Exists(backupPath))
        {
            UserSaveData recovered = ReadUser(backupPath);
            WriteUser(recovered, true, CancellationToken.None);
            return recovered;
        }

        return new UserSaveData { UserId = Guid.NewGuid().ToString("N") };
    }

    private static UserSaveData ReadUser(string path)
    {
        string json = File.ReadAllText(path, Encoding.UTF8);
        UserSaveData data;
        try
        {
            data = JsonUtility.FromJson<UserSaveData>(json);
        }
        catch (ArgumentException exception)
        {
            throw new InvalidDataException("User save contains invalid JSON.", exception);
        }

        if (data == null || data.Version < 0 || data.CompletedGames < 0)
        {
            throw new InvalidDataException("User save contains invalid profile data.");
        }

        if (data.Version > UserSaveData.CURRENT_VERSION)
        {
            throw new NotSupportedException("User save was created by a newer application version.");
        }

        // Version zero represents a profile written before versioning was introduced.
        data.Version = UserSaveData.CURRENT_VERSION;
        if (string.IsNullOrWhiteSpace(data.UserId))
        {
            data.UserId = Guid.NewGuid().ToString("N");
        }

        return data;
    }

    private void WriteUser(UserSaveData data, bool isRecovery, CancellationToken cancellation)
    {
        if (data.Version != UserSaveData.CURRENT_VERSION || string.IsNullOrWhiteSpace(data.UserId) || data.CompletedGames < 0)
        {
            throw new InvalidDataException("Cannot save an invalid user profile.");
        }

        Directory.CreateDirectory(Path.GetDirectoryName(savePath));
        string temporaryPath = savePath + "." + Guid.NewGuid().ToString("N") + ".tmp";
        byte[] bytes = Encoding.UTF8.GetBytes(JsonUtility.ToJson(data, true));
        try
        {
            using (var stream = new FileStream(temporaryPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                stream.Write(bytes, 0, bytes.Length);
                stream.Flush(true);
            }

            cancellation.ThrowIfCancellationRequested();
            if (File.Exists(savePath))
            {
                string previousPath = isRecovery ? savePath + ".corrupt-" + Guid.NewGuid().ToString("N") : savePath + ".bak";
                File.Replace(temporaryPath, savePath, previousPath);
            }
            else
            {
                File.Move(temporaryPath, savePath);
            }
        }
        finally
        {
            if (File.Exists(temporaryPath))
            {
                File.Delete(temporaryPath);
            }
        }
    }
}
