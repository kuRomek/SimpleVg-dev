namespace kuRomek.SimpleVG
{
    public struct SaveSettingsData
    {
        public ICloudSaveProvider CloudSaveProvider;
        public SaveConflictResolution ConflictResolution;
        public ISaveConflictResolver ConflictResolver;
    }
}