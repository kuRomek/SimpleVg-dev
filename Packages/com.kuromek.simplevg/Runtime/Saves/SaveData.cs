using MemoryPack;

namespace kuRomek.SimpleVg
{
    [MemoryPackable]
    public partial class SaveData<T>
    {
        public T Data { get; }
        public long LastModifiedUtc { get; set; }
        public long Revision { get; set; }

        public SaveData(T data, long lastModifiedUtc, long revision)
        {
            Data = data;
            LastModifiedUtc = lastModifiedUtc;
            Revision = revision;
        }
    }
}
