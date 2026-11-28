using System;
using System.Collections.Generic;

namespace Nexyl.Workflow.Editor
{
    /// <summary>
    /// The project data that the constants are generated from (FR-WF-01, DATA_DICTIONARY 3.8). The editor reads it
    /// from the Tag Manager and the build profile; tests build it directly.
    /// </summary>
    public sealed class ConstantsSnapshot
    {
        /// <summary>Creates a snapshot.</summary>
        /// <param name="tags">Tag names in Tag Manager order.</param>
        /// <param name="layers">Named layers as (index, name), ordered by index.</param>
        /// <param name="sortingLayers">Sorting layer names in Tag Manager order.</param>
        /// <param name="scenes">Enabled build scenes as (build index, path), ordered by build index.</param>
        public ConstantsSnapshot(IReadOnlyList<string> tags, IReadOnlyList<KeyValuePair<int, string>> layers,
            IReadOnlyList<string> sortingLayers, IReadOnlyList<KeyValuePair<int, string>> scenes)
        {
            Tags = tags ?? throw new ArgumentNullException(nameof(tags));
            Layers = layers ?? throw new ArgumentNullException(nameof(layers));
            SortingLayers = sortingLayers ?? throw new ArgumentNullException(nameof(sortingLayers));
            Scenes = scenes ?? throw new ArgumentNullException(nameof(scenes));
        }

        /// <summary>Tag names.</summary>
        public IReadOnlyList<string> Tags { get; }

        /// <summary>Named layers as (index, name).</summary>
        public IReadOnlyList<KeyValuePair<int, string>> Layers { get; }

        /// <summary>Sorting layer names.</summary>
        public IReadOnlyList<string> SortingLayers { get; }

        /// <summary>Enabled build scenes as (build index, path).</summary>
        public IReadOnlyList<KeyValuePair<int, string>> Scenes { get; }
    }
}
