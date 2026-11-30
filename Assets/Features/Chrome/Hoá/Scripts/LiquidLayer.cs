
using UnityEngine;
using UnityEngine.UI;

public class LiquidLayer : MonoBehaviour
{
    [Header("Liquid Visual")]
    [SerializeField] private Image layerImage;

    // Kiểm tra lớp có chứa dung dịch hay không
    public bool IsFilled
    {
        get
        {
            return layerImage != null && layerImage.color.a > 0.01f;
        }
    }

    // Lấy màu hiện tại của lớp dung dịch
    public Color CurrentColor
    {
        get
        {
            return layerImage != null
                ? layerImage.color
                : Color.clear;
        }
    }

    private void Awake()
    {
        // Tự động lấy Image nếu chưa được gán
        if (layerImage == null)
        {
            layerImage = GetComponent<Image>();
        }
    }

    // Đặt màu cho lớp dung dịch
   public void SetColor(Color newColor)
{
    if (layerImage == null)
    {
        Debug.LogError($"[{transform.parent.parent.name}/{name}] Layer Image is NULL!");
        return;
    }

    newColor.a = 1f;
    layerImage.color = newColor;

    Debug.Log(
        $"Tube: {transform.parent.parent.name} | " +
        $"Layer: {name} | " +
        $"Color: {layerImage.color} | " +
        $"Alpha: {layerImage.color.a}"
    );
}
    // Xóa dung dịch khỏi lớp
    public void Clear()
    {
        if (layerImage == null) return;

        Color color = layerImage.color;
        color.a = 0f;
        layerImage.color = color;
    }

    // Lấy màu của lớp
    public Color GetColor()
    {
        return CurrentColor;
    }
}
