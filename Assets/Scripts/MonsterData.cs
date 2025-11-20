using UnityEngine;

[CreateAssetMenu(fileName = "MonsterData", menuName = "Scriptable Objects/MonsterData")]
public class MonsterData : ScriptableObject
{
    [SerializeField]
    private string name;

    [SerializeField]
    private MonsterType type;

    [SerializeField]
    private float range;

    [SerializeField]
    private bool canCombat;

    [SerializeField]
    private float speed;

    [SerializeField]
    private float damage;

    [SerializeField]
    private float health;

    [SerializeField]
    [TextArea]
    private string dialogue;

    [SerializeField]
    private MonsterAbility[] abilities;

    public string Name=>name;
    public MonsterType Type=>type;
    public float Range=> range;
    public bool CanCombat=>canCombat;
    public float Speed=>speed;
    public float Damage=>damage;
    public float Health=>health;
    public string Dialogue=>dialogue;

    public MonsterAbility[] Abilities => abilities;
}

public enum MonsterType
{
     none,
     zombie,
     dragon,
     beast
}
