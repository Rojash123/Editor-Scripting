using UnityEditor;
using UnityEngine;
[CustomPropertyDrawer(typeof(SeparatorAttributes))]
public class SeparatorDrawer : DecoratorDrawer
{
    public override void OnGUI(Rect position)
    {
        SeparatorAttributes separatorAttributes=attribute as SeparatorAttributes;
        Rect rect = new Rect(position.xMin,position.yMin+separatorAttributes.spacing,position.width,separatorAttributes.height);
        EditorGUI.DrawRect(rect, Color.blue);
    }

    public override float GetHeight()
    {
        SeparatorAttributes separatorAttributes = attribute as SeparatorAttributes;
        return separatorAttributes.spacing+separatorAttributes.height+separatorAttributes.spacing;
    }
}
