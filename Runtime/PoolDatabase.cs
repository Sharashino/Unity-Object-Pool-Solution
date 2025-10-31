using System.Collections.Generic;
using UnityEngine;

namespace PoolSolution.Runtime
{
	[CreateAssetMenu(fileName = "PoolDatabase", menuName = "Optimization/Pooling/Pool Database")]
	public class PoolDatabase : ScriptableObject
	{
		[Header("Pool Configurations")]
		public List<PoolConfig> pools = new();
	}
}