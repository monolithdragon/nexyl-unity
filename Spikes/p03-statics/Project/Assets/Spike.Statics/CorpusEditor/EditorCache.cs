// P03-T03 spike (throwaway). Editor-only static state: survives play mode by design.
namespace Spike.Statics.Corpus.Editor
{
    public static class EditorCache
    {
        [Expect(Risk.Info, true)] public static int s_editorCounter;
    }
}
