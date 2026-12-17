using UnityEngine;

namespace kuRomek.SimpleVg
{
    public class View : MonoBehaviour
    {
        protected Presenter Presenter { get; private set; }
        protected Model Model { get; private set; }

        private void Update()
        {
            if (Presenter is IUpdatable updatable)
                updatable.Update(Time.deltaTime);

            OnUpdate();
        }

        private void LateUpdate()
        {
            if (Presenter is ILateUpdatable lateUpdatable)
                lateUpdatable.LateUpdate(Time.deltaTime);

            OnLateUpdate();
        }

        private void FixedUpdate()
        {
            if (Presenter is IFixedUpdatable fixedUpdatable)
                fixedUpdatable.FixedUpdate(Time.fixedDeltaTime);

            OnFixedUpdate();
        }

        public void Initialize(Model model, Presenter presenter)
        {
            Model = model;
            Presenter = presenter;
        }

        protected virtual void OnUpdate()
        {
        }

        protected virtual void OnLateUpdate()
        {
        }

        protected virtual void OnFixedUpdate()
        {
        }
    }
}
