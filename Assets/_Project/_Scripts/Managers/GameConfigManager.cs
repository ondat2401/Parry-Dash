/* Auto-refactored file
 * Project namespace: OTD.Managers
 * Note: This file was automatically moved into the OTD utils structure and wrapped with namespace.
 * Please review manually for complex constructs (partial classes, multiple namespaces, conditional compilation).
 */

using System;
using System.Collections.Generic;
using UnityEngine;
using OTD.Utils.Patterns;


namespace OTD.Managers
{
public class GameConfigManager : SingletonMonoDontDestroy<GameConfigManager>
{
    [SerializeField] private List<GameConfigBase> configs = new(); 
    private Dictionary<Type, GameConfigBase> configDict = new();

    protected override void Awake()
    {
        base.Awake();

        configDict.Clear();
        foreach (var config in configs)
        {
            if (config == null) continue;
            var type = config.GetType();
            if (!configDict.ContainsKey(type))
            {
                configDict[type] = config;
            }
            else
            {
                Debug.LogWarning($"[GameConfigManager] Duplicate config type detected: {type.Name}");
            }
        }
    }

    /// <summary>
    /// Get config by type (generic).
    /// Example: GetConfig<PlayerConfig>()
    /// </summary>
    public T GetConfig<T>() where T : GameConfigBase
    {
        if (configDict.TryGetValue(typeof(T), out var config))
            return config as T;

        Debug.LogError($"[GameConfigManager] Config of type {typeof(T).Name} not found!");
        return null;
    }

    /// <summary>
    /// Get config by runtime type
    /// </summary>
    public GameConfigBase GetConfig(Type type)
    {
        if (configDict.TryGetValue(type, out var config))
            return config;

        Debug.LogError($"[GameConfigManager] Config of type {type.Name} not found!");
        return null;
    }
}
}
