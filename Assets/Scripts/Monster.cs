using UnityEngine;

public class Monster : MonoBehaviour
{
    [SerializeField] private string name;

    [SerializeField] private string description;

    [SeparatorAttributes(20,2)]

    [SerializeField] private MonsterData monsterData;

    public MonsterData MonsterData => monsterData;
}
