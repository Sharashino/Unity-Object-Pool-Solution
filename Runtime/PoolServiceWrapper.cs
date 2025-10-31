using UnityEngine;

namespace PoolSolution.Runtime
{
	public class PoolServiceWrapper : MonoBehaviour, IPoolService
	{
		private ObjectPoolManager poolManager;

		private void Awake()
		{
			poolManager = GetComponent<ObjectPoolManager>();
		}

		public T Get<T>(string key) where T : class => poolManager.Get<T>(key);
		public void Return<T>(string key, T item) where T : class => poolManager.Return(key, item);
		public ParticleSystem GetVFX(string key, Vector3 pos, Quaternion rot) => poolManager.GetVFX(key, pos, rot);
		public AudioSource PlaySFX(string key, AudioClip clip, float volume = 1f, float delayReturn = 2f) => poolManager.PlaySFX(key, clip, volume, delayReturn);
	}
}