using System;
using UnityEditor;
using UnityEngine;

namespace IndependentProviders
{
    [InitializeOnLoad]
    public static class First
    {
        public static GameObject Target;
        public static int Clicks;
        public static int StandaloneDraws;
        public static float Width;

        static First() => EditorApplication.hierarchyWindowItemOnGUI += Standalone;

        public static void RegisterHierarchyDecorator(Action<Func<GameObject, float>, Action<GameObject, Rect>> add)
        {
            add(Measure, Draw);
            EditorApplication.hierarchyWindowItemOnGUI -= Standalone;
        }

        private static float Measure(GameObject obj) => obj == Target ? Width : 0;

        private static void Draw(GameObject obj, Rect rect)
        {
            if (GUI.Button(rect, "A"))
                Clicks++;
        }

        private static void Standalone(int id, Rect row)
        {
            if (Target == null || Target.GetInstanceID() != id || !(Width > 0))
                return;
            StandaloneDraws++;
            row.xMin = row.xMax - Width;
            Draw(Target, row);
        }
    }

    [InitializeOnLoad]
    public static class Second
    {
        public static int Clicks;

        public static void RegisterHierarchyDecorator(Action<Func<GameObject, float>, Action<GameObject, Rect>> add)
        {
            add(obj => obj == First.Target ? 20 : 0, (obj, rect) =>
            {
                if (GUI.Button(rect, "B"))
                    Clicks++;
            });
        }
    }
}
