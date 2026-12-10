using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Nadaked.ProjectSetup.Editor
{
    /// <summary>
    /// Creates a GameObject hierarchy from indented text or Unicode tree notation.
    /// </summary>
    public sealed class HierarchyCreatorWindow : EditorWindow
    {
        private const string MenuPath = "Tools/Setup/Create Hierarchy...";

        private string _hierarchyText = string.Empty;
        private Transform _parent;
        private Vector2 _scrollPosition;

        [MenuItem(MenuPath)]
        private static void OpenWindow()
        {
            var window = GetWindow<HierarchyCreatorWindow>(
                true,
                "Create Hierarchy"
            );

            window.minSize = new Vector2(450f, 500f);
            window._parent = Selection.activeTransform;
            window.Show();
        }

        private void OnGUI()
        {
            EditorGUILayout.Space(10f);

            EditorGUILayout.LabelField("Parent", EditorStyles.boldLabel);
            _parent = (Transform)EditorGUILayout.ObjectField(
                _parent,
                typeof(Transform),
                true
            );

            EditorGUILayout.Space(10f);

            EditorGUILayout.HelpBox(
                "Paste the hierarchy directly. Indentation and tree characters " +
                "(├──, └──, │) are supported.\n\n" +
                "Objects created under a Canvas use RectTransform; all others " +
                "use Transform.",
                MessageType.Info
            );

            EditorGUILayout.Space(5f);
            EditorGUILayout.LabelField("Hierarchy", EditorStyles.boldLabel);

            _scrollPosition = EditorGUILayout.BeginScrollView(_scrollPosition);
            _hierarchyText = EditorGUILayout.TextArea(
                _hierarchyText,
                GUILayout.ExpandHeight(true)
            );
            EditorGUILayout.EndScrollView();

            EditorGUILayout.Space(10f);

            using (new EditorGUI.DisabledScope(
                       string.IsNullOrWhiteSpace(_hierarchyText)))
            {
                if (GUILayout.Button("Create Hierarchy", GUILayout.Height(35f)))
                    CreateHierarchy();
            }

            EditorGUILayout.Space(5f);
        }

        private void CreateHierarchy()
        {
            var lines = _hierarchyText.Split(
                new[] { '\r', '\n' },
                StringSplitOptions.RemoveEmptyEntries
            );

            if (lines.Length == 0)
                return;

            var undoGroup = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Create Hierarchy");

            var objectsByDepth = new Dictionary<int, Transform>();
            GameObject firstCreatedObject = null;
            var createdCount = 0;

            foreach (var rawLine in lines)
            {
                if (string.IsNullOrWhiteSpace(rawLine))
                    continue;

                var parsedLine = ParseLine(rawLine);

                if (string.IsNullOrWhiteSpace(parsedLine.Name))
                    continue;

                var parent = GetParent(parsedLine, objectsByDepth);
                var createdObject = CreateGameObject(parsedLine.Name, parent);

                if (firstCreatedObject == null)
                    firstCreatedObject = createdObject;

                objectsByDepth[parsedLine.Depth] = createdObject.transform;
                RemoveDeeperEntries(objectsByDepth, parsedLine.Depth);
                createdCount++;
            }

            Undo.CollapseUndoOperations(undoGroup);

            if (firstCreatedObject == null)
                return;

            Selection.activeGameObject = firstCreatedObject;
            Debug.Log($"Created {createdCount} hierarchy object(s).");
        }

        private Transform GetParent(
            ParsedLine parsedLine,
            IReadOnlyDictionary<int, Transform> objectsByDepth
        )
        {
            if (parsedLine.Depth == 0)
                return _parent;

            Transform parent;

            if (objectsByDepth.TryGetValue(parsedLine.Depth - 1, out parent))
                return parent;

            Debug.LogWarning(
                $"Parent not found for '{parsedLine.Name}' " +
                $"at depth {parsedLine.Depth}. Using the selected parent instead."
            );

            return _parent;
        }

        private static ParsedLine ParseLine(string line)
        {
            var depth = 0;
            var index = 0;

            // Read parent blocks in Unicode tree notation: "│   " or "    ".
            while (index + 4 <= line.Length)
            {
                var block = line.Substring(index, 4);

                if (block != "│   " && block != "    ")
                    break;

                depth++;
                index += 4;
            }

            if (StartsWithAt(line, index, "├── ") ||
                StartsWithAt(line, index, "└── "))
            {
                depth++;
                index += 4;
            }
            else if (StartsWithAt(line, index, "├──") ||
                     StartsWithAt(line, index, "└──"))
            {
                depth++;
                index += 3;
            }
            else if (index == 0)
            {
                ParseWhitespaceIndentation(line, ref depth, ref index);
            }

            return new ParsedLine(line.Substring(index).Trim(), depth);
        }

        private static void ParseWhitespaceIndentation(
            string line,
            ref int depth,
            ref int index
        )
        {
            var spaceCount = 0;

            while (index < line.Length)
            {
                if (line[index] == '\t')
                {
                    depth++;
                    index++;
                    continue;
                }

                if (line[index] != ' ')
                    break;

                spaceCount++;
                index++;
            }

            // Two spaces are one indentation level for pasted plain-text trees.
            depth += spaceCount / 2;
        }

        private static bool StartsWithAt(string source, int index, string value)
        {
            return index + value.Length <= source.Length &&
                   string.Compare(
                       source,
                       index,
                       value,
                       0,
                       value.Length,
                       StringComparison.Ordinal
                   ) == 0;
        }

        private static GameObject CreateGameObject(
            string objectName,
            Transform parent
        )
        {
            var useRectTransform = IsInsideCanvas(parent);
            var gameObject = useRectTransform
                ? new GameObject(objectName, typeof(RectTransform))
                : new GameObject(objectName);

            Undo.RegisterCreatedObjectUndo(gameObject, $"Create {objectName}");

            if (parent != null)
            {
                Undo.SetTransformParent(
                    gameObject.transform,
                    parent,
                    $"Parent {objectName}"
                );
            }

            ResetTransform(gameObject.transform);
            return gameObject;
        }

        private static bool IsInsideCanvas(Transform parent)
        {
            return parent != null &&
                   parent.GetComponentInParent<Canvas>(true) != null;
        }

        private static void ResetTransform(Transform transform)
        {
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;
            transform.localScale = Vector3.one;

            var rectTransform = transform as RectTransform;

            if (rectTransform != null)
                rectTransform.anchoredPosition = Vector2.zero;
        }

        private static void RemoveDeeperEntries(
            Dictionary<int, Transform> dictionary,
            int currentDepth
        )
        {
            var keysToRemove = new List<int>();

            foreach (var depth in dictionary.Keys)
            {
                if (depth > currentDepth)
                    keysToRemove.Add(depth);
            }

            foreach (var key in keysToRemove)
                dictionary.Remove(key);
        }

        private readonly struct ParsedLine
        {
            public string Name { get; }
            public int Depth { get; }

            public ParsedLine(string name, int depth)
            {
                Name = name;
                Depth = depth;
            }
        }
    }
}
