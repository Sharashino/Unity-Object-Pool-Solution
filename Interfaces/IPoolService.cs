using UnityEngine;

namespace _Pawnshop.Optimization.Pooling
{
	public interface IPoolService
	{
		T Get<T>(string key) where T : class;
		void Return<T>(string key, T item) where T : class;
		ParticleSystem GetVFX(string key, Vector3 pos, Quaternion rot);
		AudioSource PlaySFX(string key, AudioClip clip, float volume = 1f, float delayReturn = 2f);
	}
}