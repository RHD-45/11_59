using System.Collections.Generic;
using UnityEngine;

public class Shortcut : MonoBehaviour
{
    [SerializeField] private GameObject prefabShortcut;
    [SerializeField] private Transform container;       // ShortcutItemHolder (có Grid Layout Group)
    [SerializeField] private Transform windowLayer;     // Kéo thẳng Panel/Layer chứa các cửa sổ vào đây
    [SerializeField] private GameObject[] shortcutList;

    private List<GameObject> activeShortcuts = new List<GameObject>();  

    private void Start()
    {   
        GenerateShortcuts();
    }

    private void GenerateShortcuts()
    {
        foreach (var item in activeShortcuts)
        {
            if (item != null) Destroy(item);
        }
        activeShortcuts.Clear();

        Transform parentTarget = container != null ? container : transform;

        for (int i = 0; i < shortcutList.Length; i++)
        {
            GameObject windowObj = shortcutList[i];
            if (windowObj == null) continue;

            GameObject newShortcut = Instantiate(prefabShortcut, parentTarget);
            activeShortcuts.Add(newShortcut);

            if (windowObj.TryGetComponent<WindowFrame>(out var windowFrame) &&
                newShortcut.TryGetComponent<ShortcutItem>(out var shortcutItem))
            {
                shortcutItem.Bind(windowFrame, windowLayer);
            }
        }
    }
}