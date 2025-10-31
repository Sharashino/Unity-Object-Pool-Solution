using Object = UnityEngine.Object;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine.Events;
using UnityEngine;

namespace PoolSolution.Runtime
{
	public class GenericPool
	{
		public UnityEvent OnExhausted => onExhausted;

		private readonly Queue<GameObject> queue = new();
		private readonly PoolConfig config;
		private readonly Transform parent;
		private readonly ObjectFactory factory = new();
		private readonly UnityEvent onExhausted = new();

		public GenericPool(PoolConfig cfg, Transform poolParent)
		{
			config = cfg;
			parent = poolParent;
		}

		public async Task InitializeAsync()
		{
			queue.Clear();
			for (int i = 0; i < config.initialSize; i++)
			{
				var obj = await CreatePooledItemAsync();
				if (obj != null) queue.Enqueue(obj);
			}
		}

		public GameObject Get()
		{
			if (queue.Count > 0)
			{
				var item = queue.Dequeue();
				ActivateItem(item);
				return item;
			}

			if (!config.allowGrowth || (config.maxGrowthSize > 0 && queue.Count >= config.maxGrowthSize))
			{
				onExhausted.Invoke();
				Debug.LogWarning($"Pool '{config.key}' exhausted; no growth allowed.");
				return null;
			}

			var newItem = CreatePooledItemSync();
			if (newItem != null)
			{
				ActivateItem(newItem);
				return newItem;
			}

			return null;
		}

		public void Return(GameObject item)
		{
			if (item == null) return;
			ResetItem(item);
			queue.Enqueue(item);
		}

		private async Task<GameObject> CreatePooledItemAsync()
		{
			var go = await factory.CreateObjectAsync(config.prefabAddress ?? "");
			if (go == null)
				return null;

			if (parent != null)
				UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(go, parent.gameObject.scene);

			go.name = go.name.Replace("(Clone)", $"_Pool{queue.Count}");
			go.transform.SetParent(parent, false);
			go.SetActive(false); // Initial inactive

			return go;
		}

		private GameObject CreatePooledItemSync() // Emergency sync for Get()
		{
			// Simplified sync version use Resources only
			var prefab = Resources.Load<GameObject>(config.prefabAddress);
			if (prefab == null) return null;

			var go = Object.Instantiate(prefab, parent, false);

			if (parent != null)
				UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(go, parent.gameObject.scene);

			go.name = go.name.Replace("(Clone)", $"_PoolDynamic");
			go.SetActive(false);

			return go;
		}

		private void ActivateItem(GameObject item)
		{
			if (item == null) return;

			// Check for IPoolable interface first
			var poolable = item.GetComponent<IPoolable>();
			if (poolable != null)
			{
				poolable.GetFromPool();
				return;
			}

			switch (config.type)
			{
				case PoolConfig.PoolType.VFX:
					var ps = item.GetComponent<ParticleSystem>();
					if (ps != null) ps.Play();
					item.SetActive(true);
					break;

				case PoolConfig.PoolType.SFX:
					item.SetActive(true);
					break;

				default:
					item.SetActive(true);
					break;
			}
		}

		private void ResetItem(GameObject item)
		{
			if (item == null) return;

			// Check for IPoolable interface first
			var poolable = item.GetComponent<IPoolable>();
			if (poolable != null)
			{
				poolable.ReturnToPool();
				return;
			}

			// Type-specific reset based on pool config
			switch (config.type)
			{
				case PoolConfig.PoolType.VFX:
					var ps = item.GetComponent<ParticleSystem>();
					if (ps != null)
					{
						ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
					}
					break;

				case PoolConfig.PoolType.SFX:
					var asrc = item.GetComponent<AudioSource>();
					if (asrc != null)
					{
						asrc.Stop();
						asrc.clip = null;
					}
					break;
			}

			// Reset transform
			item.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
			item.transform.localScale = Vector3.one;
			item.transform.SetParent(parent, false);
			item.SetActive(false);
		}
	}
}