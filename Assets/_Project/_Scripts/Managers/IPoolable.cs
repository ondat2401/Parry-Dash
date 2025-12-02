/* Auto-refactored file
 * Project namespace: OTD.Managers
 * Note: This file was automatically moved into the OTD utils structure and wrapped with namespace.
 * Please review manually for complex constructs (partial classes, multiple namespaces, conditional compilation).
 */

using UnityEngine;


namespace OTD.Managers
{
public interface IPoolable
{
    void OnSpawn();   // Called when object taken from pool
    void OnDespawn(); // Called when object returned
}
}
