using System;
using System.Collections.Generic;
using System.Reflection;

namespace kuRomek.SimpleVg
{
    public class SimpleDI
    {
        private readonly Dictionary<Type, object> _container = new();
        private readonly List<IUpdatable> _updatables = new();
        private readonly List<IFixedUpdatable> _fixedUpdatables = new();
        private readonly List<ILateUpdatable> _lateUpdatables = new();

        public SimpleDI()
        {
            ObjectFactory.AttachContainer(this);
        }

        public void Register<T>(T instance)
        {
            _container[typeof(T)] = instance;

            if (instance is IUpdatable updatable)
                _updatables.Add(updatable);

            if (instance is IFixedUpdatable fixedUpdatable)
                _fixedUpdatables.Add(fixedUpdatable);

            if (instance is ILateUpdatable lateUpdatable)
                _lateUpdatables.Add(lateUpdatable);
        }

        public T Resolve<T>()
        {
            return (T)_container[typeof(T)];
        }

        public void Update(float deltaTime)
        {
            foreach (var updatable in _updatables)
                updatable.Update(deltaTime);
        }

        public void FixedUpdate(float deltaTime)
        {
            foreach (var fixedUpdatable in _fixedUpdatables)
                fixedUpdatable.FixedUpdate(deltaTime);
        }

        public void LateUpdate(float deltaTime)
        {
            foreach (var lateUpdatable in _lateUpdatables)
                lateUpdatable.LateUpdate(deltaTime);
        }

        public void InjectConstructors(object target)
        {
            var type = target.GetType();

            while (type != null)
            {
                var methods = type.GetMethods(BindingFlags.Instance | BindingFlags.Public |
                    BindingFlags.NonPublic | BindingFlags.DeclaredOnly);

                foreach (var method in methods)
                {
                    if (method.Name != "Construct") continue;

                    var parameters = method.GetParameters();
                    var args = new object[parameters.Length];

                    for (int i = 0; i < parameters.Length; i++)
                        args[i] = Resolve(parameters[i].ParameterType);

                    method.Invoke(target, args);
                }

                type = type.BaseType;
            }
        }

        private object Resolve(Type type)
        {
            if (_container.TryGetValue(type, out var @object))
                return @object;

            throw new Exception($"Object of type {type} not registered");
        }
    }
}
