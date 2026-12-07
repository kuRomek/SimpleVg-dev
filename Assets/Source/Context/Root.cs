using System;
using System.Collections.Generic;
using kuRomek.SimpleVG;
using UnityEngine;

public class Root : MonoBehaviour
{
    [SerializeField, Range(1f, 20f)] private float _spawnCooldown = 3f;

    private readonly SimpleDI _container = new();
    private readonly List<IDisposable> _disposables = new();

    private void Awake()
    {
        // Different objects initialization goes here

        Register(new SpawnTestSystem(_spawnCooldown));

        InjectScene();
    }

    private void Update()
    {
        _container.Update(Time.deltaTime);
    }

    private void LateUpdate()
    {
        _container.LateUpdate(Time.deltaTime);
    }

    private void FixedUpdate()
    {
        _container.FixedUpdate(Time.fixedDeltaTime);
    }

    private void OnDestroy()
    {
        for (int i = _disposables.Count - 1; i >= 0; i--)
            _disposables[i].Dispose();

        _disposables.Clear();
    }

    private T Register<T>(T @object) where T : class
    {
        _container.Register(@object);
        return @object;
    }

    private void InjectScene()
    {
        foreach (var @object in FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            _container.InjectConstructors(@object);
    }

    private T Track<T>(T disposable) where T : IDisposable
    {
        _disposables.Add(disposable);

        return disposable;
    }
}
