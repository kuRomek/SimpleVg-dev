using UnityEngine;

namespace kuRomek.SimpleVG
{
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
            return Inject(Object.Instantiate(prefab, position, rotation, parent));
        }

        public static T Inject<T>(T @object) where T : class
        {
            _container.InjectConstructors(@object);
            return @object;
        }
    }
}