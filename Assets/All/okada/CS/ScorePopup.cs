using TMPro;
using UnityEngine;

public class ScorePopup : MonoBehaviour
{
    [SerializeField] private TextMeshPro text;

    public void Setup(int value, Color color, string displayName)
    {
        if (text == null)
        {
            text = GetComponentInChildren<TextMeshPro>();
        }

        // ï\é¶óp
        int absValue = Mathf.Abs(value);

        // êFÇ≈ïÑçÜ
        string sign = color == Color.blue ? "-" : "+";

        text.text = $"{sign}{absValue}";
        text.color = color;
    }
}
