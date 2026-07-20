using UnityEngine;

namespace SST.ConfigProvider
{
    /// <summary>
    /// Base class for all configs. Derive your <see cref="ScriptableObject"/> config assets from this so they can be
    /// gathered into a <see cref="ConfigCollection"/> and resolved by type through <see cref="IConfigProvider"/>.
    /// </summary>
    public abstract class Config : ScriptableObject { }
}