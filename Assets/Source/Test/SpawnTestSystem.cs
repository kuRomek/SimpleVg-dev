using kuRomek.SimpleVG;
using UnityEngine;

public class SpawnTestSystem : IUpdatable
{
    private int _enemyCountCurrent;
    private float _cooldown;
    private float _secondsLeft;

    public SpawnTestSystem(float cooldown)
    {
        _cooldown = cooldown;
        _secondsLeft = cooldown;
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

    private void SpawnEnemy()
    {
        EnemyView enemyView = ObjectFactory.Create(Configs.Test.EnemyPrefab, default);

        Enemy enemy = new(enemyView.transform);
        EnemyPresenter enemyPresenter = new(enemyView, enemy);
        enemyView.Initialize(enemy, enemyPresenter);
        AudioPlayer.PlaySoundEffect(Configs.Test.SpawnSound, enemy.Transform.position);

        _enemyCountCurrent++;
        _secondsLeft = _cooldown;
    }
}
