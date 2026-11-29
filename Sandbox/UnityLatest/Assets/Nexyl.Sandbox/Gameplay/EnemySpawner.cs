using Nexyl.Inspector;
using UnityEngine;

namespace Nexyl.Sandbox.Gameplay
{
    /// <summary>
    /// P06-T07 demo: a production-like game component that uses the wave 1 inspector attributes (ROADMAP P06,
    /// 4th condition, until the owner's game project is available, D-057 1.).
    /// </summary>
    public sealed partial class EnemySpawner : MonoBehaviour
    {
        [BoxGroup("Spawn"), Required("Assign the enemy prefab to spawn.")]
        [SerializeField] private GameObject? _enemyPrefab;

        [BoxGroup("Spawn"), OnValueChanged(nameof(RecalculateInterval))]
        [SerializeField, Min(0.1f)] private float _enemiesPerSecond = 1f;

        [BoxGroup("Spawn"), ReadOnly]
        [SerializeField] private float _spawnInterval = 1f;

        [SerializeField] private bool _useWaves;

        [FoldoutGroup("Waves", true), ShowIf(nameof(_useWaves))]
        [SerializeField] private int _waveCount = 3;

        [FoldoutGroup("Waves"), ShowIf(nameof(_useWaves)), InfoBox("A pause of 0 starts the next wave at once.", VisibleIf = nameof(HasNoPause))]
        [SerializeField] private float _pauseBetweenWaves = 5f;

        [HorizontalGroup("Area"), DisableIf(nameof(_useSceneBounds))]
        [SerializeField] private float _width = 10f;

        [HorizontalGroup("Area"), DisableIf(nameof(_useSceneBounds))]
        [SerializeField] private float _depth = 10f;

        [SerializeField] private bool _useSceneBounds;

        [SerializeField] private int _spawnedInEditor;

        public float SpawnInterval => _spawnInterval;

        public int WaveCount => _useWaves ? _waveCount : 1;

        public float PauseBetweenWaves => _useWaves ? _pauseBetweenWaves : 0f;

        /// <summary>The spawn area around the spawner; with scene bounds the caller decides the area.</summary>
        public Vector2 AreaSize => _useSceneBounds ? Vector2.zero : new Vector2(_width, _depth);

        private bool HasNoPause() => _pauseBetweenWaves <= 0f;

        private void RecalculateInterval()
        {
            _spawnInterval = 1f / Mathf.Max(0.1f, _enemiesPerSecond);
        }

        [Button("Spawn one now"), BoxGroup("Spawn")]
        private void SpawnOne()
        {
            if (_enemyPrefab != null)
            {
                _spawnedInEditor++;
            }
        }

        [Button]
        private void ResetCounter()
        {
            _spawnedInEditor = 0;
        }
    }
}
