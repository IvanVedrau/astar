using TMPro;
using UnityEngine;

public class TileView : MonoBehaviour
{
    public SpriteRenderer Square;
    public TextMeshPro FText;
    public TextMeshPro GText;
    public TextMeshPro HText;

    private void Awake()
    {
        FText.sortingOrder = 1;
        GText.sortingOrder = 1;
        HText.sortingOrder = 1;
    }

    public void SetCosts(float g, float h, float f)
    {
        GText.text = g.ToString("F1");
        HText.text = h.ToString("F1");
        FText.text = f.ToString("F1");
    }

    public void Clear()
    {
        GText.text = "";
        HText.text = "";
        FText.text = "";
    }
}