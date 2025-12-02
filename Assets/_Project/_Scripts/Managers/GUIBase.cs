/* Auto-refactored file
 * Project namespace: OTD.Managers
 * Note: This file was automatically moved into the OTD utils structure and wrapped with namespace.
 * Please review manually for complex constructs (partial classes, multiple namespaces, conditional compilation).
 */

using UnityEngine;


namespace OTD.Managers
{
public abstract class GUIBase : MonoBehaviour
{
    [HideInInspector] public string GUIName;
    public class Data { }

    public virtual void OnShow(Data data = null)
    {
        //
    }
    public virtual void OnClose()
    {
        //
    }
}
}
