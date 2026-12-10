namespace kuRomek.SimpleVG
{
    public interface ISaveConflictResolver
    {
        SaveData<T> ResolveConflicts<T>(SaveData<T> local, SaveData<T> cloud);
    }
}
