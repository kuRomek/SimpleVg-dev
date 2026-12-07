using kuRomek.SimpleVG;
using UnityEngine;

public static class Configs
{
    public static TestConfig Test { get; private set; }

    public static void Load()
    {
        Test = Resources.Load<TestConfig>(nameof(Test));
    }
}