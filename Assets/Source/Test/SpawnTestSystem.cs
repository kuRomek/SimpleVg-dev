using System.Collections.Generic;
using kuRomek.SimpleVg;
using UnityEngine;

public class SpawnTestSystem : IUpdatable
{
    private readonly SaveSystem _saveSystem;
    private readonly List<(int Id, Transform Data)> _enemiesData = new();

    private int _enemyCountCurrent = 0;
    private float _cooldown;
    private float _secondsLeft;

    public SpawnTestSystem(float cooldown, SaveSystem saveSystem)
    {
        _cooldown = cooldown;
        _saveSystem = saveSystem;
        _secondsLeft = cooldown;

        saveSystem.BeforeSave += UpdateTransformsSave;

        LoadSave();
    }

    void IUpdatable.Update(float deltaTime)
    {
        if (_enemyCountCurrent >= Configs.Test.EnemyCountMax)
            return;

        _secondsLeft = Mathf.Max(0f, _secondsLeft - deltaTime);

        if (_secondsLeft == 0f)
            SpawnEnemy();

        if (InputController.Current.SpawnedEnemy)
            SpawnEnemy();
    }

    private void LoadSave()
    {
        foreach (var enemy in _saveSystem.CurrentState.Enemies)
            SpawnEnemy(enemy.Value.Position, enemy.Value.Rotation, true);
    }

    private void SpawnEnemy(Vector3? position = null, Quaternion? rotation = null, bool silent = false)
    {
        Vector3 actualPosition = position == null ? default : (Vector3)position;
        Quaternion actualRotation = rotation == null ? Quaternion.identity : (Quaternion)rotation;

        EnemyView enemyView = ObjectFactory.Create(Configs.Test.EnemyPrefab, actualPosition, actualRotation);

        Enemy enemy = new(enemyView.transform, ++_enemyCountCurrent);
        EnemyPresenter enemyPresenter = new(enemyView, enemy);
        enemyView.Initialize(enemy, enemyPresenter);

        if (silent == false)
            AudioPlayer.PlaySoundEffect(AudioTrack.Sounds, Configs.Test.SpawnSound, enemy.Transform.position);

        _enemiesData.Add((_enemyCountCurrent, enemy.Transform));

        _secondsLeft = _cooldown;
    }

    private void UpdateTransformsSave()
    {
        foreach (var (Id, Data) in _enemiesData)
            _saveSystem.SetEnemy(Id, Data.position, Data.rotation);
    }
}
