
using System;
using System.Collections.Generic;
using UnityEngine;

public class ChemicalTube : MonoBehaviour
{
    [Header("Tube Configuration")]
    [SerializeField] private LiquidLayer[] liquidLayers;

    public int Capacity => liquidLayers != null ? liquidLayers.Length : 0;
    private Color[] initialColors;
    private bool[] initialFilledStates;
    public int LiquidCount
    {
        get
        {
            if (liquidLayers == null)
                return 0;

            int count = 0;

            foreach (LiquidLayer layer in liquidLayers)
            {
                if (layer != null && layer.IsFilled)
                    count++;
            }

            return count;
        }
    }

    public bool IsEmpty => LiquidCount == 0;

    public bool IsFull => Capacity > 0 && LiquidCount >= Capacity;

    private void Awake()
    {
        // Lấy toàn bộ LiquidLayer hiện có trong ống.
        liquidLayers = GetComponentsInChildren<LiquidLayer>(true);

        // Sắp xếp từ dưới lên trên theo tên:
        // LiquidLayer_01 -> LiquidLayer_02 -> LiquidLayer_03 -> LiquidLayer_04
        Array.Sort(
            liquidLayers,
            (a, b) => string.CompareOrdinal(a.name, b.name)
        );

        if (Capacity != 4)
        {
            Debug.LogWarning(
                $"[{name}] Expected 4 layer slots, found {Capacity}."
            );
        }
    }

    // Lấy lớp chất lỏng trên cùng.
    public LiquidLayer GetTopLayer()
    {
        if (liquidLayers == null)
            return null;

        for (int i = liquidLayers.Length - 1; i >= 0; i--)
        {
            if (liquidLayers[i] != null &&
                liquidLayers[i].IsFilled)
            {
                return liquidLayers[i];
            }
        }

        return null;
    }

    // Tìm slot trống từ dưới lên.
    public LiquidLayer GetNextEmptyLayer()
    {
        if (liquidLayers == null)
            return null;

        foreach (LiquidLayer layer in liquidLayers)
        {
            if (layer != null && !layer.IsFilled)
                return layer;
        }

        return null;
    }

    // Lấy 1 lớp trên cùng ra khỏi ống.
    public bool RemoveTopLayer(out Color removedColor)
    {
        removedColor = Color.clear;

        LiquidLayer topLayer = GetTopLayer();

        if (topLayer == null)
            return false;

        removedColor = topLayer.CurrentColor;
        topLayer.Clear();

        return true;
    }

    // Thêm 1 lớp màu vào slot trống.
    public bool AddLiquid(Color color)
    {
        LiquidLayer emptyLayer = GetNextEmptyLayer();

        if (emptyLayer == null)
        {
            Debug.LogWarning($"[{name}] No empty layer!");
            return false;
        }

        emptyLayer.SetColor(color);

        return emptyLayer.IsFilled;
    }

    // Hoàn thành task nếu có ít nhất 3 lớp cùng màu.
    public bool IsComplete(int requiredSameColorLayers)
    {
        if (requiredSameColorLayers <= 0 ||
            liquidLayers == null)
        {
            return false;
        }

        List<Color> colors = new List<Color>();
        List<int> counts = new List<int>();

        foreach (LiquidLayer layer in liquidLayers)
        {
            if (layer == null || !layer.IsFilled)
                continue;

            Color currentColor = layer.CurrentColor;
            bool matched = false;

            for (int i = 0; i < colors.Count; i++)
            {
                if (ApproximatelySameColor(
                    colors[i],
                    currentColor))
                {
                    counts[i]++;
                    matched = true;

                    if (counts[i] >= requiredSameColorLayers)
                        return true;

                    break;
                }
            }

            if (!matched)
            {
                colors.Add(currentColor);
                counts.Add(1);
            }
        }

        return false;
    }

    private bool ApproximatelySameColor(Color a, Color b)
    {
        return Mathf.Abs(a.r - b.r) < 0.01f &&
               Mathf.Abs(a.g - b.g) < 0.01f &&
               Mathf.Abs(a.b - b.b) < 0.01f;
    }
    // Lưu trạng thái ban đầu của các layer
public void CaptureInitialState()
{
    if (liquidLayers == null)
        return;

    initialColors = new Color[liquidLayers.Length];
    initialFilledStates = new bool[liquidLayers.Length];

    for (int i = 0; i < liquidLayers.Length; i++)
    {
        LiquidLayer layer = liquidLayers[i];

        if (layer == null)
            continue;

        initialColors[i] = layer.CurrentColor;
        initialFilledStates[i] = layer.IsFilled;
    }

    Debug.Log($"[{name}] Initial state captured.");
}

// Khôi phục trạng thái ban đầu
public void ResetToInitialState()
{
    if (liquidLayers == null ||
        initialColors == null ||
        initialFilledStates == null)
    {
        Debug.LogWarning($"[{name}] Initial state was not captured.");
        return;
    }

    for (int i = 0; i < liquidLayers.Length; i++)
    {
        LiquidLayer layer = liquidLayers[i];

        if (layer == null)
            continue;

        if (initialFilledStates[i])
        {
            layer.SetColor(initialColors[i]);
        }
        else
        {
            layer.Clear();
        }
    }

    Debug.Log($"[{name}] Reset completed.");
}
}
