using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(MonsterAbility))]
public class MonsterAbilityEditor : PropertyDrawer
{
    private SerializedProperty name;
    private SerializedProperty type;
    private SerializedProperty damage;
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label,property);

        name=property.FindPropertyRelative("name");
        type=property.FindPropertyRelative("type");
        damage = property.FindPropertyRelative("damage");

        Rect rect = new Rect(position.min.x, position.min.y, position.size.x, EditorGUIUtility.singleLineHeight);
        property.isExpanded=EditorGUI.Foldout(rect, property.isExpanded, new GUIContent("Ability"));
        if (property.isExpanded)
        {
            EditorGUIUtility.labelWidth = 60;
            NameField(position);
            DamageField(position);
            TypeField(position);
        }
        EditorGUI.EndProperty();
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        int NoOfLines = 1;
        if (property.isExpanded) 
        {
            NoOfLines = 3;
        }

        return NoOfLines*EditorGUIUtility.singleLineHeight+0.8f;
    }

    void NameField(Rect position)
    {
        float xpos=position.xMin, ypos=position.yMin+EditorGUIUtility.singleLineHeight;
        float width=position.size.x*0.4f, height= EditorGUIUtility.singleLineHeight;
        Rect rect=new Rect(xpos, ypos, width, height);
        EditorGUI.PropertyField(rect, name, new GUIContent("Name"));
    }
    void DamageField(Rect position)
    {
        float xpos = position.xMin+position.size.x*0.5f, ypos = position.yMin + EditorGUIUtility.singleLineHeight;
        float width = position.size.x * 0.5f, height = EditorGUIUtility.singleLineHeight;
        Rect rect = new Rect(xpos, ypos, width, height);
        EditorGUI.PropertyField(rect, damage, new GUIContent("Damage"));
    }
    void TypeField(Rect position)
    {
        float xpos = position.xMin + position.size.x * 0.5f, ypos = position.yMin + EditorGUIUtility.singleLineHeight*2+0.8f;
        float width = position.size.x * 0.5f, height = EditorGUIUtility.singleLineHeight;
        Rect rect = new Rect(xpos, ypos, width, height);
        EditorGUI.PropertyField(rect, type,new GUIContent("Type"));
    }
}
