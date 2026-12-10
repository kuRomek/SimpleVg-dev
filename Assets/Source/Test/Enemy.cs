using kuRomek.SimpleVG;
using UnityEngine;

public class Enemy : Model
{
    public Enemy(Transform transform, int id) : base(transform)
    {
        Id = id;
    }

    public int Id { get; }
}
