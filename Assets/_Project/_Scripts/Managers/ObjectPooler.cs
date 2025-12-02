/* Auto-refactored file
 * Project namespace: OTD.Managers
 * Note: This file was automatically moved into the OTD utils structure and wrapped with namespace.
 * Please review manually for complex constructs (partial classes, multiple namespaces, conditional compilation).
 */

using System.Collections.Generic;
using OTD.Utils.DebugTools;
using OTD.Utils.Patterns;
using UnityEngine;


namespace OTD.Managers
{
[System.Serializable]
public class PoolPrefabSetting
{
    public PoolingObject prefab;
    public int preloadCount = 0;
    public int maxSize = -1; // -1 = unlimited
}

public class ObjectPooler : SingletonMonoDontDestroy<ObjectPooler>
{
    [Header("Pool Settings")]
    public List<PoolPrefabSetting> poolPrefabs = new();

    private Transform hiddenRoot;
    private Dictionary<string, Queue<PoolingObject>> poolDict = new();
    private Dictionary<string, PoolingObject> prefabDict = new();
    private Dictionary<string, int> maxSizeDict = new();

    protected override void Awake()
    {
        base.Awake();

        hiddenRoot = new GameObject("[ObjectPool_Hidden]").transform;

        foreach (var setting in poolPrefabs)
        {
            if (setting.prefab != null)
                Preload(setting.prefab, setting.preloadCount, setting.maxSize);
        }
    }

    // Preload
    public void Preload<T>(T prefab, int count, int maxSize = -1) where T : PoolingObject
    {
        string key = prefab.GetType().Name;
        if (!poolDict.ContainsKey(key))
            poolDict[key] = new Queue<PoolingObject>();

        if (!prefabDict.ContainsKey(key))
            prefabDict[key] = prefab;

        maxSizeDict[key] = maxSize;

        for (int i = 0; i < count; i++)
        {
            var obj = CreateNew(prefab, Vector3.zero, Quaternion.identity, hiddenRoot);
            Return(obj);
        }
    }

    // ✅ Get by string name
    public PoolingObject Get(string poolName, Vector3 pos, Quaternion rot, Transform parent)
    {
        string key = poolName;

        if (!poolDict.ContainsKey(key))
        {
            SDebug.LogWarning($"❌ Pool '{key}' not found!");
            return null;
        }

        var queue = poolDict[key];
        PoolingObject obj;

        if (queue.Count > 0)
        {
            obj = queue.Dequeue();
            obj.transform.SetPositionAndRotation(pos, rot);
            obj.transform.parent = parent;
            obj.gameObject.SetActive(true);
        }
        else
        {
            var prefab = prefabDict[key];
            obj = CreateNew(prefab, pos, rot, parent);
        }

        obj.OnSpawn();
        obj.name = $"{key}_Instance";
        return obj;
    }



    // Return
    public void Return(PoolingObject poolingObj)
    {
        if (poolingObj.OriginPrefab == null)
        {
            SDebug.LogWarning($"⚠️ Object {poolingObj.name} missing OriginPrefab, destroying instead.");
            Destroy(poolingObj.gameObject);
            return;
        }

        poolingObj.OnDespawn();

        string key = poolingObj.OriginPrefab.name;

        if (!poolDict.ContainsKey(key))
            poolDict[key] = new Queue<PoolingObject>();

        int maxSize = maxSizeDict.ContainsKey(key) ? maxSizeDict[key] : -1;
        if (maxSize > 0 && poolDict[key].Count >= maxSize)
        {
            Destroy(poolingObj.gameObject);
            return;
        }

        poolingObj.gameObject.SetActive(false);
        poolingObj.transform.SetParent(hiddenRoot);
        poolDict[key].Enqueue(poolingObj);
    }

    private PoolingObject CreateNew<T>(T prefab, Vector3 pos, Quaternion rot, Transform parent) where T : PoolingObject
    {
        var obj = Instantiate(prefab, pos, rot, parent);
        obj.OriginPrefab = prefab.gameObject;
        return obj;
    }
}
}
