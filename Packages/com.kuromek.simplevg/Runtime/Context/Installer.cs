using UnityEngine;

namespace kuRomek.SimpleVg
{
    public abstract class Installer : MonoBehaviour
    {
        public void Initialize()
        {
            DontDestroyOnLoad(gameObject);
            Install();
        }

        protected abstract void Install();
    }
}
