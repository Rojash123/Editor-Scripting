using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MonsterSelectorScript : EditorWindow
{
    private MonsterType selectedMonsterType=MonsterType.none;
    private MonsterType previousSelected = MonsterType.none;
    private List<GameObject> selectableGameobject = new List<GameObject>();

    [MenuItem("MonsterMenu/selector")]
    public static void OnShowWindow()
    {
        GetWindow<MonsterSelectorScript>("Monster Selector");
    }
    private void OnGUI()
    {
        GUILayout.Label("Selection Filters", EditorStyles.boldLabel);
        selectedMonsterType = (MonsterType)EditorGUILayout.EnumPopup("MonsterType", selectedMonsterType);

        EditorGUILayout.Space(5);
        if(GUILayout.Button("Select All"))
        {
            SelectMonster();
        }

        EditorGUILayout.Space(5);
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Previous"))
        {
            Previous();
        }
        if (GUILayout.Button("Next"))
        {
            Next();
        }
        EditorGUILayout.EndHorizontal();
    }
    void SelectMonster()
    {
        Selection.objects=selectableGameobject.ToArray();
    }
    void Previous()
    {
       
    }
    void Next()
    {

    }
    void UpdateSelectable()
    {
        selectableGameobject.Clear();
        Monster[] monsters = FindObjectsByType<Monster>(FindObjectsSortMode.None);
        foreach (Monster monster in monsters)
        {
            if (monster.MonsterData.Type == selectedMonsterType)
            {
                selectableGameobject.Add(monster.gameObject);
            }
        }
    }
}
