# Share Hierarchy row space

HierarchyDecorator (HD) can place your controls beside other tools on each GameObject row. Your editor assembly needs only Unity and .NET. Keep your existing standalone Hierarchy callback so the tool also works in projects without HD.

## Add one registration method

Put the following method on an `[InitializeOnLoad]` class. HD looks for this exact public static signature on the first editor update after scripts load. The class can be internal and use your own namespace.

```csharp
public static void RegisterHierarchyDecorator(Action<Func<GameObject, float>, Action<GameObject, Rect>> add)
{
    add(GetWidth, Draw);
    EditorApplication.hierarchyWindowItemOnGUI -= Standalone;
}
```

Call `add` synchronously, once per control. Unsubscribe your own standalone callback last, after all calls succeed. If HD is absent, your static constructor subscribes as usual and the registration method is never called. Unity reloads both assemblies when HD is installed or removed.

## Working example for Unity 2022.3

Save this in an Editor folder. The button selects objects with an Animator. Use your own visibility settings and target checks in `GetWidth`.

```csharp
using System;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
internal static class AnimatorButton
{
    static AnimatorButton() => EditorApplication.hierarchyWindowItemOnGUI += Standalone;

    public static void RegisterHierarchyDecorator(Action<Func<GameObject, float>, Action<GameObject, Rect>> add)
    {
        add(GetWidth, Draw);
        EditorApplication.hierarchyWindowItemOnGUI -= Standalone;
    }

    private static float GetWidth(GameObject obj) => obj.TryGetComponent<Animator>(out _) ? 48f : 0f;

    private static void Draw(GameObject obj, Rect rect)
    {
        if (GUI.Button(rect, "Select", EditorStyles.miniButton))
            Selection.activeGameObject = obj;
    }

    private static void Standalone(int id, Rect row)
    {
        var obj = EditorUtility.InstanceIDToObject(id) as GameObject;
        if (obj == null)
            return;
        float width = GetWidth(obj);
        if (width <= 0 || width > row.width)
            return;
        row.xMin = row.xMax - width;
        Draw(obj, row);
    }
}
```

## Layout and input

- Return the required width in Unity GUI points. Return zero to hide the control. Keep measurement cheap and consistent across IMGUI events. A hidden control takes no space.
- HD places controls from right to left in ordinal order of assembly-qualified type name, then in registration order. It leaves two points between controls. The object label takes priority. A control that does not fit is skipped and later controls can still fit.
- Use the supplied rectangle for both drawing and input. HD calls the same delegate for repaint and input, including events over other rows. Use fixed-rectangle IMGUI controls such as `GUI.Button`. Balance any GUI scopes and restore state you change.
- HD draws the row background first. It gives tag, layer and component controls the remaining space. Minimal Mode only affects HD's own columns.
- A registration exception discards that class's registrations. A measurement or drawing exception is logged and disables that control until scripts reload. Unity's `ExitGUIException` propagates normally.

HD cannot reserve space for tools that draw independently without registering. To test your integration, try two controls, narrow the window, drag out of a button before releasing, then run the same tool in a project without HD.
