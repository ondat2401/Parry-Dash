/* Auto-refactored file
 * Project namespace: OTD.Utils.Patterns
 * Note: This file was automatically moved into the OTD utils structure and wrapped with namespace.
 * Please review manually for complex constructs (partial classes, multiple namespaces, conditional compilation).
 */

using UnityEngine;


namespace OTD.Utils.Patterns
{
public class SingletonMonoDontDestroy<T> : MonoBehaviour where T : MonoBehaviour
{
    private static T singleton;
    public static bool IsInstanceValid() => singleton != null;

    protected virtual void Awake()
    {
        if (singleton == null)
        {
            singleton = this as T;
            DontDestroyOnLoad(gameObject);
        }
        else if (singleton != this)
        {
            Destroy(gameObject);
        }
    }

    protected virtual void OnDestroy()
    {
        if (singleton == this)
            singleton = null;
    }

    public static T Instance
    {
        get
        {
            if (!Application.isPlaying) return null;
            if (singleton == null)
                singleton = FindObjectOfType<T>();
            return singleton;
        }
    }
}

/// <summary>
/// Singleton bình thường (destroy khi scene thay đổi)
/// </summary>
public class SingletonMono<T> : MonoBehaviour where T : MonoBehaviour
{
    private static T singleton;
    public static bool IsInstanceValid() => singleton != null;

    protected virtual void Awake()
    {
        if (singleton == null)
        {
            singleton = this as T;
        }
        else if (singleton != this)
        {
            Destroy(gameObject);
        }
    }

    protected virtual void OnDestroy()
    {
        if (singleton == this)
            singleton = null;
    }

    public static T Instance
    {
        get
        {
            if (!Application.isPlaying) return null;
            if (singleton == null)
                singleton = FindObjectOfType<T>();
            return singleton;
        }
    }
}
}
