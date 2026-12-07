using UnityEngine;

public static class ObjectFactory
{
    private static SimpleDI _container;

    public static void AttachContainer(SimpleDI container)
    {
        _container = container;
    }

    public static T Create<T>(T prefab, Vector3 position, Quaternion rotation = default, Transform parent = null)
        where T : MonoBehaviour
    {
        T instance = Object.Instantiate(prefab, position, rotation, parent);

        _container.InjectConstructors(instance);

        return instance;
    }
}
