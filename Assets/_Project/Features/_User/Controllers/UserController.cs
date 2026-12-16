using System;
using System.Threading;
using Cysharp.Threading.Tasks;

public sealed class UserController
{
    private readonly IUserRepository repository;
    private readonly SemaphoreSlim operationGate = new SemaphoreSlim(1, 1);

    public UserModel Model { get; private set; }
    public bool IsInitialized => Model != null;

    public UserController(IUserRepository repository)
    {
        this.repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public async UniTask InitializeAsync(CancellationToken cancellation)
    {
        await operationGate.WaitAsync(cancellation).AsUniTask();
        try
        {
            if (IsInitialized)
            {
                return;
            }

            UserSaveData data = await repository.LoadAsync(cancellation);
            await repository.SaveAsync(data, cancellation);
            Model = new UserModel(data);
        }
        finally
        {
            operationGate.Release();
        }
    }

    public async UniTask RecordCompletedGameAsync(CancellationToken cancellation)
    {
        await operationGate.WaitAsync(cancellation).AsUniTask();
        try
        {
            if (!IsInitialized)
            {
                throw new InvalidOperationException("User must be initialized before recording progress.");
            }

            UserSaveData updated = Model.CreateSaveData();
            updated.CompletedGames = checked(updated.CompletedGames + 1);
            await repository.SaveAsync(updated, cancellation);
            Model.ApplyCompletedGames(updated.CompletedGames);
        }
        finally
        {
            operationGate.Release();
        }
    }
}
