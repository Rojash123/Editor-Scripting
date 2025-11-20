using UnityEngine;

[System.AttributeUsage(System.AttributeTargets.Field,AllowMultiple =true)]
public class SeparatorAttributes : PropertyAttribute
{
    public readonly float spacing;
    public readonly float height;

    public SeparatorAttributes(float spacing=10, float height = 1)
    {
        this.spacing = spacing;
        this.height = height;
    }
}
