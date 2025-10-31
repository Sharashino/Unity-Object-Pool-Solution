using UnityEngine;

namespace PoolSolution.Interfaces
{
	public interface IPoolable
	{
		GameObject PoolableObject { get; }
		void GetFromPool();
		void ReturnToPool();
	}
}