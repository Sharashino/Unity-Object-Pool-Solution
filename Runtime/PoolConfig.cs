using UnityEngine;
using System;

namespace PoolSolution.Runtime
{
	[Serializable]
	public class PoolConfig
	{
		[Header("Pool Settings")]
		public string key;
		public int initialSize = 10;
		public int maxGrowthSize = 20;
		public bool allowGrowth = true;
		public string prefabAddress;

		[Header("Type-Specific")]
		public PoolType type = PoolType.Object;

		public enum PoolType
		{
			Object,
			VFX,
			SFX
		}
	}
}