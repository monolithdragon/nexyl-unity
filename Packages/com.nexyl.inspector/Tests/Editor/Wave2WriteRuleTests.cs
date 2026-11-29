using System.Collections.Generic;
using System.Linq;
using Nexyl.Inspector.Editor.Drawing;
using Nexyl.Inspector.Editor.Tree;
using Nexyl.Inspector.Tests;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Nexyl.Inspector.Editor.Tests
{
    /// <summary>
    /// L3, ROADMAP P07 ("the wave 2 attributes are tested"): every wave 2 attribute (FR-INS-08) under the write rule,
    /// in three branches: Undo/Redo, prefab override, multi-object editing. The edited member is the attributed field,
    /// written the way its drawer writes it (through the value source).
    /// </summary>
    internal sealed class Wave2WriteRuleTests
    {
        private const string Folder = "Assets/NexylWave2Tests_Temp";

        // A method, not a static field: no static state (D-052).
        private static string[] Attributes() => new[]
        {
            "ValueDropdown", "TypePicker", "ValidateInput", "TabGroup", "InlineEditor", "AssetsOnly", "SceneObjectsOnly", "MinMaxSlider",
            "MinMaxSliderInt", "PreviewField",
        };

        private readonly List<Object> _created = new List<Object>();

        [SetUp]
        public void SetUp()
        {
            Undo.ClearAll();
            if (!AssetDatabase.IsValidFolder(Folder))
            {
                AssetDatabase.CreateFolder("Assets", "NexylWave2Tests_Temp");
            }
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var o in _created)
            {
                if (o != null && !EditorUtility.IsPersistent(o))
                {
                    Object.DestroyImmediate(o);
                }
            }

            _created.Clear();
            AssetDatabase.DeleteAsset(Folder);
            Undo.ClearAll();
        }

        [TestCaseSource(nameof(Attributes))]
        public void UndoRedo_Attribute_RevertsAndReappliesTheEdit(string attribute)
        {
            var target = NewTarget();
            var before = Read(target, attribute);
            Undo.IncrementCurrentGroup();

            using var tree = InspectorTree.Build(new SerializedObject(target));
            Act(tree, attribute, 0);
            Undo.IncrementCurrentGroup();
            var after = Read(target, attribute);
            Assert.That(after, Is.Not.EqualTo(before), "the edit changed the field");

            Undo.PerformUndo();
            Assert.That(Read(target, attribute), Is.EqualTo(before), "Undo reverts the edit");
            Undo.PerformRedo();
            Assert.That(Read(target, attribute), Is.EqualTo(after), "Redo reapplies it");
        }

        [TestCaseSource(nameof(Attributes))]
        public void PrefabOverride_Attribute_RecordsTheFieldOnTheInstanceOnly(string attribute)
        {
            var source = new GameObject("wave2-prefab");
            source.AddComponent<Wave2Target>();
            var prefab = PrefabUtility.SaveAsPrefabAsset(source, Folder + "/Wave2.prefab");
            Object.DestroyImmediate(source);
            var instanceGo = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            _created.Add(instanceGo);
            var instance = instanceGo.GetComponent<Wave2Target>();
            var assetBefore = Read(prefab.GetComponent<Wave2Target>(), attribute);

            using var tree = InspectorTree.Build(new SerializedObject(instance));
            Act(tree, attribute, 0);

            var modified = PrefabUtility.GetPropertyModifications(instanceGo).Where(m => m.target is Wave2Target).Select(m => m.propertyPath).ToList();
            Assert.That(modified.Any(p => p == Field(attribute) || p.StartsWith(Field(attribute) + ".", System.StringComparison.Ordinal)
                                          || (attribute == "TypePicker" && p.StartsWith("managedReferences", System.StringComparison.Ordinal))),
                Is.True, attribute + ": override of " + Field(attribute) + " in [" + string.Join(", ", modified) + "]");
            Assert.That(Read(prefab.GetComponent<Wave2Target>(), attribute), Is.EqualTo(assetBefore), "the prefab asset itself is unchanged");
            Assert.That(Read(instance, attribute), Is.Not.EqualTo(assetBefore));
        }

        [TestCaseSource(nameof(Attributes))]
        public void MultiEdit_Attribute_WritesEverySelectedObject(string attribute)
        {
            var a = NewTarget();
            var b = NewTarget();
            b.count = 9;

            using var tree = InspectorTree.Build(new SerializedObject(new Object[] { a, b }));
            Act(tree, attribute, 1);

            Assert.That(Read(a, attribute), Is.EqualTo(Read(b, attribute)));
            Assert.That(Read(a, attribute), Is.Not.EqualTo(Read(NewTarget(), attribute)));
            Assert.That(b.count, Is.EqualTo(9), "members that were not edited keep their own value");
            Assert.That(a.count, Is.EqualTo(1));
        }

        private void Act(InspectorTree tree, string attribute, int variant)
        {
            var node = tree.FindProperty(Field(attribute))!;
            Assert.That(node.Spec, Is.Not.Null, attribute);
            node.Source.SetValue(NewValue(attribute, variant), "Set " + attribute);
        }

        private object? NewValue(string attribute, int variant)
        {
            switch (attribute)
            {
                case "ValueDropdown": return variant == 0 ? 5 : 2;
                case "TypePicker": return TypePickerDrawer.Create(variant == 0 ? typeof(Wave2Circle) : typeof(Wave2Square));
                case "ValidateInput": return 40 + variant;
                case "TabGroup": return 50 + variant;
                case "InlineEditor":
                    var settings = ScriptableObject.CreateInstance<Wave2Settings>();
                    AssetDatabase.CreateAsset(settings, Folder + "/Settings" + variant + "_" + _created.Count + ".asset");
                    _created.Add(settings);
                    return settings;
                case "AssetsOnly":
                    var go = new GameObject("asset-source");
                    var asset = PrefabUtility.SaveAsPrefabAsset(go, Folder + "/Asset" + variant + "_" + _created.Count + ".prefab");
                    Object.DestroyImmediate(go);
                    _created.Add(asset);
                    return asset;
                case "SceneObjectsOnly":
                    var scene = new GameObject("scene-object-" + variant);
                    _created.Add(scene);
                    return scene;
                case "MinMaxSlider": return new Vector2(1f + variant, 9f);
                case "MinMaxSliderInt": return new Vector2Int(20 + variant, 80);
                default:
                    var texture = new Texture2D(2, 2);
                    AssetDatabase.CreateAsset(texture, Folder + "/Icon" + variant + "_" + _created.Count + ".asset");
                    _created.Add(texture);
                    return texture;
            }
        }

        private static string Field(string attribute)
        {
            switch (attribute)
            {
                case "ValueDropdown": return "speed";
                case "TypePicker": return "shape";
                case "ValidateInput": return "validated";
                case "TabGroup": return "advanced";
                case "InlineEditor": return "settings";
                case "AssetsOnly": return "assetOnly";
                case "SceneObjectsOnly": return "sceneOnly";
                case "MinMaxSlider": return "range";
                case "MinMaxSliderInt": return "intRange";
                default: return "icon";
            }
        }

        private static object? Read(Wave2Target t, string attribute)
        {
            switch (attribute)
            {
                case "ValueDropdown": return t.speed;
                case "TypePicker": return t.shape == null ? "null" : t.shape.GetType().Name;
                case "ValidateInput": return t.validated;
                case "TabGroup": return t.advanced;
                case "InlineEditor": return t.settings == null ? null : t.settings.name;
                case "AssetsOnly": return t.assetOnly == null ? null : t.assetOnly.name;
                case "SceneObjectsOnly": return t.sceneOnly == null ? null : t.sceneOnly.name;
                case "MinMaxSlider": return t.range;
                case "MinMaxSliderInt": return t.intRange;
                default: return t.icon == null ? null : t.icon.name;
            }
        }

        private Wave2Target NewTarget()
        {
            var go = new GameObject("wave2");
            _created.Add(go);
            return go.AddComponent<Wave2Target>();
        }
    }
}
