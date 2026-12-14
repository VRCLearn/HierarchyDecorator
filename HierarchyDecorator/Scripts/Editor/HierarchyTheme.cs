// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace VRCLearn.HierarchyDecorator.Editor
{
    internal enum LetterCase { Original, Capitals, Lowercase }

    [Serializable]
    internal sealed class Heading
    {
        public string title = "Heading";
        public string pattern = "";
        public bool enabled = true;
        public bool regularExpression;
        public bool requireSpace = true;
        public bool divider;
        public Font font;
        public int size = 11;
        public FontStyle weight = FontStyle.Bold;
        public TextAnchor anchor = TextAnchor.MiddleCenter;
        public LetterCase casing = LetterCase.Capitals;
        public Color paperLight = new Color32(170, 170, 170, 255);
        public Color inkLight = new Color32(45, 45, 45, 255);
        public Color paperDark = new Color32(45, 45, 45, 255);
        public Color inkDark = Color.white;

        [NonSerialized] private Regex expression;
        [NonSerialized] private string checkedPattern;
        [NonSerialized] private string problem;
        [NonSerialized] private GUIStyle lettering;
        [NonSerialized] private bool dark;

        internal Color Background => EditorGUIUtility.isProSkin ? paperDark : paperLight;

        internal GUIStyle Lettering
        {
            get
            {
                if (lettering != null && dark == EditorGUIUtility.isProSkin)
                    return lettering;
                dark = EditorGUIUtility.isProSkin;
                lettering = new GUIStyle(EditorStyles.label)
                {
                    font = font,
                    fontStyle = weight,
                    fontSize = Mathf.Max(1, size),
                    alignment = anchor,
                    clipping = TextClipping.Clip,
                    padding = new RectOffset(),
                    richText = false,
                    wordWrap = false
                };
                lettering.normal.textColor = dark ? inkDark : inkLight;
                return lettering;
            }
        }

        internal void ResetLayout() => lettering = null;

        internal string Problem
        {
            get
            {
                if (string.IsNullOrEmpty(pattern))
                    return "Enter a prefix or expression.";
                if (!regularExpression)
                    return null;
                if (pattern == checkedPattern)
                    return problem;
                checkedPattern = pattern;
                problem = null;
                expression = null;
                try
                {
                    // A name is evaluated on the editor thread. Stop a pathological match once.
                    expression = new Regex(@"\A(?:" + pattern + ")", RegexOptions.CultureInvariant,
                        TimeSpan.FromMilliseconds(15));
                    if (expression.GetGroupNumbers().Length < 2)
                        problem = "Use a capture group for the heading text.";
                }
                catch (ArgumentException)
                {
                    problem = "Check the regular expression.";
                }
                return problem;
            }
        }

        internal string LabelFor(string name)
        {
            if (!enabled || Problem != null)
                return null;
            string label;
            if (regularExpression)
            {
                try
                {
                    Match match = expression.Match(name);
                    if (!match.Success)
                        return null;
                    var parts = new StringBuilder();
                    foreach (int index in expression.GetGroupNumbers())
                        if (index != 0)
                            parts.Append(match.Groups[index].Value);
                    label = parts.ToString();
                }
                catch (RegexMatchTimeoutException)
                {
                    problem = "Matching timed out. Edit the expression to try again.";
                    return null;
                }
            }
            else
            {
                int offset = pattern.Length;
                if (!name.StartsWith(pattern, StringComparison.Ordinal) ||
                    (requireSpace && (offset >= name.Length || name[offset] != ' ')))
                    return null;
                label = name.Substring(offset).Trim();
            }
            if (divider)
                return name;
            return Format(label);
        }

        internal string Format(string label) => casing switch
        {
            LetterCase.Capitals => label.ToUpperInvariant(),
            LetterCase.Lowercase => label.ToLowerInvariant(),
            _ => label
        };
    }

    internal readonly struct RowTitle
    {
        internal readonly Heading rule;
        internal readonly string text;
        internal RowTitle(Heading rule, string text)
        {
            this.rule = rule;
            this.text = text;
        }
        internal bool ReplacesLabel => rule != null && !rule.divider;
    }

    [Serializable]
    internal sealed class HierarchyTheme
    {
        public bool showTags = true;
        public bool showLayers = true;
        public bool showIcons = true;
        public Color dividerColor = new Color32(86, 125, 168, 255);
        public bool sceneHighlight = true;
        public Color sceneColor = new Color32(41, 41, 41, 50);
        public int sceneThickness = 16;
        public Color lightEven = new Color32(204, 204, 204, 255);
        public Color lightOdd = new Color32(195, 195, 195, 255);
        public Color darkEven = new Color32(62, 62, 62, 255);
        public Color darkOdd = new Color32(57, 57, 57, 255);
        public List<Heading> headings = new List<Heading>
        {
            new Heading { title = "Heading", pattern = "=" },
            new Heading
            {
                title = "Subheading", pattern = "-", size = 10, anchor = TextAnchor.MiddleLeft,
                paperDark = new Color32(60, 60, 60, 255), inkDark = new Color32(219, 219, 219, 255),
                paperLight = new Color32(203, 203, 203, 255), inkLight = new Color32(63, 63, 63, 255)
            },
            new Heading
            {
                title = "Accent", pattern = "+", size = 10, inkLight = Color.white,
                paperLight = new Color32(98, 162, 195, 255), paperDark = new Color32(68, 114, 166, 255)
            }
        };

        [NonSerialized] private readonly Dictionary<string, RowTitle> names = new Dictionary<string, RowTitle>();

        internal void Invalidate()
        {
            names.Clear();
            foreach (var rule in headings)
                rule.ResetLayout();
        }

        internal RowTitle Resolve(string name)
        {
            if (names.TryGetValue(name, out RowTitle result))
                return result;
            foreach (Heading rule in headings)
            {
                string display = rule.LabelFor(name);
                if (display == null)
                    continue;
                result = new RowTitle(rule, display);
                break;
            }
            if (names.Count >= 2048)
                names.Clear();
            names.Add(name, result);
            return result;
        }

        internal Color Stripe(Rect row)
        {
            bool even = (Mathf.RoundToInt(row.y / row.height) & 1) == 0;
            return EditorGUIUtility.isProSkin ? (even ? darkEven : darkOdd) : (even ? lightEven : lightOdd);
        }
    }
}
