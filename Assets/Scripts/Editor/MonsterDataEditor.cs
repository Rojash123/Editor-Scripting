using Codice.CM.Common;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(MonsterData))]
public class MonsterDataEditor : Editor
{
    public SerializedProperty name;
    public SerializedProperty type;
    public SerializedProperty range;
    public SerializedProperty canCombat;
    public SerializedProperty speed;
    public SerializedProperty damage;
    public SerializedProperty health;
    public SerializedProperty dialogue;
    public SerializedProperty abilities;


    private void OnEnable()
    {
        name = serializedObject.FindProperty("name");
        type = serializedObject.FindProperty("type");
        range = serializedObject.FindProperty("range");
        canCombat = serializedObject.FindProperty("canCombat");
        speed = serializedObject.FindProperty("speed");
        damage = serializedObject.FindProperty("damage");
        health = serializedObject.FindProperty("health");
        dialogue = serializedObject.FindProperty("dialogue");
        abilities = serializedObject.FindProperty("abilities");
    }

    public override void OnInspectorGUI()
    {
        serializedObject.UpdateIfRequiredOrScript();

        EditorGUILayout.LabelField("Information", EditorStyles.boldLabel);
        EditorGUILayout.Space(10);

        EditorGUILayout.PropertyField(name,new GUIContent("Name"));

        EditorGUILayout.LabelField("Range", EditorStyles.boldLabel);
        range.floatValue= EditorGUILayout.Slider(range.floatValue, 0, 20);

        EditorGUILayout.PropertyField(type, new GUIContent("Monster Type"));
        if (type.enumValueIndex == 0)
        {
            EditorGUILayout.HelpBox("Please select a monster type", MessageType.Warning);
        }

        EditorGUILayout.Space(10);
        EditorGUILayout.PropertyField(canCombat, new GUIContent("Can Combat"));


        if (canCombat.boolValue == true)
        {
            EditorGUILayout.LabelField("Combat Data", EditorStyles.boldLabel);
            EditorGUILayout.Space(10);

            EditorGUI.indentLevel++;
            EditorGUIUtility.labelWidth = 70;

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.PropertyField(speed, new GUIContent("Speed"));
            EditorGUILayout.PropertyField(speed, new GUIContent("Speed"));
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.PropertyField(speed, new GUIContent("Speed"));
            if(GUILayout.Button("Random Stats"))
            {
                RandomStats();
            }
            EditorGUILayout.EndHorizontal();
            EditorGUI.indentLevel--;
        }

        EditorGUILayout.LabelField("Dialogue Data", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(dialogue, new GUIContent("Dialogue"));

        EditorGUILayout.Space(10);

        EditorGUILayout.PropertyField(abilities, new GUIContent("Ability"));

        serializedObject.ApplyModifiedProperties();
    }

    private void RandomStats()
    {
        speed.floatValue=UnityEngine.Random.Range(0f, 20f);
        damage.floatValue = UnityEngine.Random.Range(0f, 20f);
        health.floatValue = UnityEngine.Random.Range(0f, 20f);
    }
}
