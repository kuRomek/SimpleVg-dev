namespace kuRomek.SimpleVg
{
    public interface ISaveConflictResolver
    {
        SaveData<T> ResolveConflicts<T>(SaveData<T> local, SaveData<T> cloud);
    }
}
