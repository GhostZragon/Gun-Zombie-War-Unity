using System.Threading;
using Cysharp.Threading.Tasks;

public interface IUserRepository
{
    UniTask<UserSaveData> LoadAsync(CancellationToken cancellation);
    UniTask SaveAsync(UserSaveData data, CancellationToken cancellation);
}
