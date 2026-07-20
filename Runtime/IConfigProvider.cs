namespace SST.ConfigProvider
{
    /// <summary>
    /// Provides type-safe access to <see cref="Config"/> assets gathered in a <see cref="ConfigCollection"/>.
    /// </summary>
    public interface IConfigProvider
    {
        /// <summary>
        /// Loads the <see cref="ConfigCollection"/> from a <c>Resources</c> folder and indexes its configs by type.
        /// Call once before the first <see cref="Get{T}"/>.
        /// </summary>
        void Initialize();

        /// <summary>
        /// Returns the config of type <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">Config type to retrieve.</typeparam>
        /// <returns>The config instance, or <c>null</c> if it is not present in the collection.</returns>
        T Get<T>() where T : Config;
    }
}