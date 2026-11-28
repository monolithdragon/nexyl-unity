// P03-T03 spike (throwaway). Reference corpus: each static member is annotated with the expected classification
// ([Expect] on the same line, so CallerLineNumber is the declaration line). Do not reformat.
using System;
using System.Collections.Generic;
using System.Text;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Spike.Statics.Corpus
{
    public static class Counters
    {
        [Expect(Risk.High, true)] public static int s_count;
        [Expect(Risk.High, true)] private static string? s_name;
        [Expect(Risk.None)] public const int Max = 10;
        [Expect(Risk.None)] public static readonly int Limit = 5;
        [Expect(Risk.None)] public static readonly string Prefix = "x";
        [Expect(Risk.High, true)] public static readonly List<int> Items = new List<int>();
        [Expect(Risk.High, true)] public static readonly Dictionary<string, int> Map = new Dictionary<string, int>();
        [Expect(Risk.None)] private static readonly object Gate = new object();
        [field: Expect(Risk.High, true)] public static int AutoProp { get; set; }
        [field: Expect(Risk.None)] public static int ReadOnlyAutoProp { get; } = 3;
        [field: Expect(Risk.High, true)] public static event Action? Changed;
        [Expect(Risk.Medium, true)] [ThreadStatic] private static int t_perThread;
        [Expect(Risk.High, true)] public static int[] s_array = new int[4];
        [Expect(Risk.High, true)] public static readonly int[] Table = { 1, 2, 3 };
        [Expect(Risk.High, true)] private static readonly Lazy<StringBuilder> s_lazy = new Lazy<StringBuilder>(() => new StringBuilder());
        [Expect(Risk.None)] private static readonly Type s_type = typeof(int);
        [Expect(Risk.High, true)] private static Action? s_callback;
        [Expect(Risk.None)] private static readonly Func<int, int> s_square = x => x * x;

        public static string Describe() => $"{s_name}{Gate}{s_type}{s_square(2)}{s_lazy.IsValueCreated}{t_perThread}{s_callback}";

        public static void Raise() => Changed?.Invoke();

        internal static void Mutate()
        {
            s_count = 42;
            s_name = "mutated";
            Items.Add(1);
            Map["k"] = 1;
            AutoProp = 7;
            Changed += () => { };
            t_perThread = 3;
            s_array = new int[1];
            Table[0] = 99;
            s_lazy.Value.Append("leak");
            s_callback = () => { };
        }
    }

    public struct Settings
    {
        [Expect(Risk.High, true)] public static float s_scale;
    }

    public static class Outer
    {
        public static class Inner
        {
            [Expect(Risk.High, true)] public static int s_depth;
        }
    }

    public static class Registry<T>
    {
        [Expect(Risk.High, true)] public static T s_last = default!;
    }

    public sealed class GameManager : MonoBehaviour
    {
        [field: Expect(Risk.High, true)] public static GameManager? Instance { get; private set; }

        internal static void CreateInstance() => Instance = new GameObject("GameManager").AddComponent<GameManager>();
    }

    public static class ManuallyReset
    {
        [Expect(Risk.Handled)] public static int s_score;
        [Expect(Risk.Handled)] public static readonly List<string> s_log = new List<string>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            s_score = 0;
            s_log.Clear();
        }
    }

    // The reset method forgets s_forgotten: the scan must not mark it as handled.
    public static class PartiallyReset
    {
        [Expect(Risk.Handled)] public static int s_reset;
        [Expect(Risk.High, true)] public static int s_forgotten;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => s_reset = 0;
    }

    [AutoStaticsCleanup]
    public partial class AutoCleaned
    {
        [Expect(Risk.Handled)] public static int s_hits;
        [Expect(Risk.Handled)] public static List<int> s_list = new List<int>();
        [Expect(Risk.Info, true)] [NoAutoStaticsCleanup] public static int s_kept;
    }

    public static class CorpusMutator
    {
        /// <summary>Simulates gameplay: changes every static of the corpus (call in play mode).</summary>
        public static void Mutate()
        {
            Counters.Mutate();
            Settings.s_scale = 2f;
            Outer.Inner.s_depth = 5;
            Registry<int>.s_last = 9;
            GameManager.CreateInstance();
            ManuallyReset.s_score = 100;
            ManuallyReset.s_log.Add("x");
            PartiallyReset.s_reset = 1;
            PartiallyReset.s_forgotten = 1;
            AutoCleaned.s_hits = 3;
            AutoCleaned.s_list.Add(1);
            AutoCleaned.s_kept = 8;
        }
    }
}
