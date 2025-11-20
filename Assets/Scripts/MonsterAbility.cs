using System;
using UnityEngine;

public enum AbilityType
{
    none,
    air,
    water,
    fire,
    earth
}
[Serializable]
public class MonsterAbility
{
    [SerializeField]
    private string name;

    [SerializeField]
    private AbilityType type;

    [SerializeField]
    private float damage;
}
