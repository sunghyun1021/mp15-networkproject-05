using UnityEngine;

public class IconDraw : MonoBehaviour
{
    [SerializeField] private Sprite[] _icons;
    [SerializeField] private Color[] _colors;

    private Sprite GetIcon(ItemType itemType)
    {
        int index = (int)itemType;
        if (index <= 0 || index >= _icons.Length) return null;

        return _icons[index];
    }

    private Color GetGradeColor(ItemGrade itemGrade)
    {
        int index = (int)itemGrade;
        if (index <= 0 || index >= _colors.Length) return _colors[0];
        
        return _colors[index];
    }
}
