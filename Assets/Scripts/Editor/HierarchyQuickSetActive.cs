using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

[InitializeOnLoad]
public class HierarchyQuickSetActive
{
    private static int size = 16;

    static HierarchyQuickSetActive()
    {
        EditorApplication.hierarchyWindowItemOnGUI += HierarchyWindowItem;
    }

    private static void HierarchyWindowItem(int instanceID, Rect selectionRect)
    {
        if (EditorUtility.InstanceIDToObject(instanceID) is GameObject gameObject)
        {
            float x = selectionRect.x - size * 1.75f;
            Rect rect = new Rect(x, selectionRect.y, size, size);

            EditorGUI.BeginChangeCheck();

            bool value = GUI.Toggle(rect, gameObject.activeSelf, string.Empty);

            if (EditorGUI.EndChangeCheck())
            {
                Undo.RecordObject(gameObject, $"Active state - {gameObject.name}");
                gameObject.SetActive(value);
            }
        }
    }

    private static void DrawRect(Rect rect, Color color, float alpa = 0.2f, string text = "")
    {
        color.a = alpa;
        GUI.color = color;
        GUI.Box(rect, text);
    }
}