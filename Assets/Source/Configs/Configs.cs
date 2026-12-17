using kuRomek.SimpleVg;
using UnityEngine;

public static class Configs
{
    public static TestConfig Test { get; private set; }
    public static SavesConfig Saves { get; private set; }

    public static void Load()
    {
        Test = Resources.Load<TestConfig>(nameof(Test));
        Saves = Resources.Load<SavesConfig>(nameof(Saves));
    }
}
