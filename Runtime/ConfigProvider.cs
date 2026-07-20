using System;
using System.Collections.Generic;
using UnityEngine;

namespace SST.ConfigProvider
{
    /// <summary>
    /// Default <see cref="IConfigProvider"/>. On <see cref="Initialize"/> it loads a <see cref="ConfigCollection"/>
    /// named "ConfigCollection" from a <c>Resources</c> folder and maps its configs by concrete type.
    /// </summary>
    public class ConfigProvider : IConfigProvider
    {
        private readonly Dictionary<Type, Config> _configMap = new();

        /// <inheritdoc/>
        public void Initialize()
        {
            var database = Resources.Load<ConfigCollection>("ConfigCollection");

            if (database == null)
            {
                Debug.LogError("[ConfigProvider] ConfigCollection not found! Make sure that it is in the Resources folder.");
                return;
            }

            foreach (var config in database.Configs)
            {
                if (config)
                {
                    _configMap[config.GetType()] = config;
                }
            }

            Resources.UnloadAsset(database);
        }

        /// <inheritdoc/>
        public T Get<T>() where T : Config
        {
            if (_configMap.TryGetValue(typeof(T), out var config))
            {
                return config as T;
            }

            Debug.LogError($"[ConfigProvider] This config ({typeof(T).Name}) not found in the ConfigCollection!");
            return null;
        }
    }
}