using UnityEngine;

namespace kuRomek.SimpleVg
{
    public class Model
    {
        public Transform Transform { get; }

        public Model(Transform transform)
        {
            Transform = transform;
        }
    }
}
