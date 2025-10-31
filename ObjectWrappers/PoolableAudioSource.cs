using PoolSolution.Interfaces;
using UnityEngine;

namespace PoolSolution.Wrappers
{
    /// <summary>
    /// Poolable wrapper for AudioSource component.
    /// Attach this to AudioSource prefabs that will be pooled.
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public class PoolableAudioSource : MonoBehaviour, IPoolable
    {
        private AudioSource audioSource;

        public GameObject PoolableObject => gameObject;

        private void Awake()
        {
            audioSource = GetComponent<AudioSource>();
        }

        public void GetFromPool()
        {
            gameObject.SetActive(true);
        }

        public void ReturnToPool()
        {
            if (audioSource != null)
            {
                audioSource.Stop();
                audioSource.clip = null;
            }
            gameObject.SetActive(false);
        }

        /// <summary>
        /// Get the AudioSource component for direct access.
        /// Use this when retrieving from pool.
        /// </summary>
        public AudioSource AudioSource => audioSource;
    }
}
