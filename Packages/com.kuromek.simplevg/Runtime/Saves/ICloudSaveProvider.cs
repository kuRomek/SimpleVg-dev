using Cysharp.Threading.Tasks;

namespace kuRomek.SimpleVg
{
    public interface ICloudSaveProvider
    {
        bool Available { get; }

        UniTask<byte[]> DownloadAsync(string slotId);
        UniTask UploadAsync(string slotId, byte[] data);
        UniTask DeleteAsync(string slotId);
    }
}
