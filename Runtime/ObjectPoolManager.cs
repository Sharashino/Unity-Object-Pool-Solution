using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Collections;
using UnityEngine;
using System;

namespace PoolSolution.Runtime
{
	public class ObjectPoolManager : MonoBehaviour
	{
		[Header("Pool Settings")]
		[SerializeField]
		private PoolDatabase poolDatabase;
		[SerializeField]
		private Transform defaultParentPrefab;

		private Transform defaultParent;
		private readonly Dictionary<string, GenericPool> pools = new();

		private void Awake()
		{
			SceneManager.sceneLoaded += OnSceneLoaded;
		}

		private async void Start()
		{
			try
			{
				await InitializePoolsAsync();
			}
			catch (Exception e)
			{
				Debug.LogException(e);
			}
		}

		private async Task InitializePoolsAsync()
		{
			if (poolDatabase?.pools == null) 
				return;

			foreach (var config in poolDatabase.pools)
			{
				var parent = GetOrCreateSceneParent(config);
				var pool = new GenericPool(config, parent);
				await pool.InitializeAsync();
				pools[config.key] = pool;
				Debug.Log($"Warmed pool '{config.key}' ({config.initialSize} items).");
			}
		}

		private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
		{
			if (mode == LoadSceneMode.Additive)
				Debug.Log($"Additive scene '{scene.name}' loaded; validating pools.");
		}

		private Transform GetOrCreateSceneParent(PoolConfig config)
		{
			// Create an organized parent as child of ObjectPoolManager
			var poolParentName = $"{config.key}_Parent";

			// Check if parent already exists (for reload scenarios)
			var existingParent = transform.Find(poolParentName);
			if (existingParent != null)
				return existingParent;

			// Create new parent GameObject
			var poolParent = new GameObject(poolParentName);
			poolParent.transform.SetParent(transform, false);
			poolParent.transform.localPosition = Vector3.zero;

			return poolParent.transform;
		}

		// Generic Get/Return by key and type
		public T Get<T>(string key) where T : class
		{
			if (!pools.TryGetValue(key, out var pool) || pool == null)
			{
				Debug.LogWarning($"Pool '{key}' not available (manager active: {gameObject.activeInHierarchy}).");
				Debug.LogWarning($"Pool '{key}' might be not warmed up, just wait...");
				return default;
			}

			var item = pool.Get();
			if (item == null)
			{
				Debug.LogWarning($"Pool '{key}' exhausted—consider increasing size.");
				return default;
			}

			// Extract component from GameObject
			return ExtractComponent<T>(item);
		}

		public void Return<T>(string key, T item) where T : class
		{
			if (!pools.TryGetValue(key, out var pool) || item == null) return;

			// Convert back to GameObject
			var go = ConvertToGameObject(item);
			if (go != null)
			{
				pool.Return(go);
			}
		}

		// VFX convenience (auto-return after lifetime)
		public ParticleSystem GetVFX(string key, Vector3 position, Quaternion rotation)
		{
			var ps = Get<ParticleSystem>(key);
			if (ps != null)
			{
				ps.transform.SetPositionAndRotation(position, rotation);
				StartCoroutine(ReturnAfterDelay(key, ps.gameObject, ps.main.duration));
			}
			return ps;
		}

		// SFX convenience (one-shot with auto-return)
		public AudioSource PlaySFX(string key, AudioClip clip, float volume = 1f, float delayReturn = 2f)
		{
			var asrc = Get<AudioSource>(key);
			if (asrc != null)
			{
				asrc.transform.position = transform.position;
				asrc.clip = clip;
				asrc.volume = volume;
				asrc.Play();
				StartCoroutine(ReturnAfterDelay(key, asrc.gameObject, delayReturn));
			}
			return asrc;
		}

		private IEnumerator ReturnAfterDelay(string key, GameObject item, float delay)
		{
			yield return new WaitForSeconds(delay);
			if (pools.TryGetValue(key, out var pool))
			{
				pool.Return(item);
			}
		}

		private T ExtractComponent<T>(GameObject go) where T : class
		{
			if (go == null) return default;

			// If requesting GameObject directly
			if (typeof(T) == typeof(GameObject))
				return go as T;

			// If requesting AudioSource (check for PoolableAudioSource wrapper)
			if (typeof(T) == typeof(AudioSource))
			{
				var poolableAudioSource = go.GetComponent<PoolableAudioSource>();
				if (poolableAudioSource != null)
					return poolableAudioSource.AudioSource as T;

				// Fallback to direct component
				return go.GetComponent<AudioSource>() as T;
			}

			// If requesting ParticleSystem
			if (typeof(T) == typeof(ParticleSystem))
				return go.GetComponent<ParticleSystem>() as T;

			// If requesting IPoolable
			if (typeof(T) == typeof(IPoolable) || typeof(IPoolable).IsAssignableFrom(typeof(T)))
				return go.GetComponent<IPoolable>() as T;

			// Generic component request
			var component = go.GetComponent<T>();
			if (component != null)
				return component;

			// Fallback: return GameObject if component not found
			Debug.LogWarning($"Component {typeof(T).Name} not found on pooled GameObject '{go.name}'. Returning GameObject instead.");
			return go as T;
		}

		private GameObject ConvertToGameObject<T>(T item) where T : class
		{
			if (item == null) return null;

			// If already GameObject
			if (item is GameObject go)
				return go;

			// If Component (AudioSource, ParticleSystem, etc.)
			if (item is Component component)
				return component.gameObject;

			// If IPoolable
			if (item is IPoolable poolable)
				return poolable.PoolableObject;

			Debug.LogWarning($"Cannot convert {typeof(T).Name} to GameObject for pooling.");
			return null;
		}

		private void OnDestroy()
		{
			SceneManager.sceneLoaded -= OnSceneLoaded;
			pools.Clear();
		}
	}
}