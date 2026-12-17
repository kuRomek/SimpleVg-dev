namespace kuRomek.SimpleVg
{
    public struct SaveSettingsData
    {
        public ICloudSaveProvider CloudSaveProvider;
        public SaveConflictResolution ConflictResolution;
        public ISaveConflictResolver ConflictResolver;
    }
}
