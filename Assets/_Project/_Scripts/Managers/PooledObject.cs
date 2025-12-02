/* Auto-refactored file
 * Project namespace: OTD.Managers
 * Note: This file was automatically moved into the OTD utils structure and wrapped with namespace.
 * Please review manually for complex constructs (partial classes, multiple namespaces, conditional compilation).
 */

using UnityEngine;


namespace OTD.Managers
{
public abstract class PoolingObject : MonoBehaviour, IPoolable
{
    public string ObjectNameKey => OriginPrefab != null ? OriginPrefab.name : name;
    [HideInInspector] public GameObject OriginPrefab;

    public virtual void OnSpawn() { }
    public virtual void OnDespawn() { }

    public void ReturnToPool()
    {
        ObjectPooler.Instance.Return(this);
    }
}
}
