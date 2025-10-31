using UnityEngine.AddressableAssets;
using Object = UnityEngine.Object;
using System.Threading.Tasks;
using UnityEngine;
using System;

namespace PoolSolution.Runtime
{
	public class ObjectFactory
	{
		public async Task<GameObject> CreateObjectAsync(string addressOrPath)
		{
			if (string.IsNullOrEmpty(addressOrPath))
			{
				Debug.LogError("Pool path/address is null or empty.");
				return null;
			}

			try
			{
				var handle = Addressables.LoadAssetAsync<GameObject>(addressOrPath);
				var prefab = await handle.Task;
				handle.Release();

				if (prefab == null)
				{
					// TODO Fallback to Resources just in case
					prefab = Resources.Load<GameObject>(addressOrPath);
					if (prefab == null)
					{
						Debug.LogError($"Prefab not found: {addressOrPath}");
						return null;
					}
				}

				var instance = Object.Instantiate(prefab);
				if (instance.TryGetComponent(out IPoolable poolable))
				{
					poolable.GetFromPool();
				}
				
				return instance;
			}
			catch (Exception e)
			{
				Debug.LogError($"Failed to load/create {addressOrPath}: {e.Message}");
				return null;
			}
		}
	}
}