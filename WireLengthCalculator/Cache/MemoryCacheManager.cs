using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;

namespace WireLengthCalculator.Cache
{
    /// <summary>
    /// 内存缓存管理器实现
    /// </summary>
    public class MemoryCacheManager : ICacheManager, IDisposable
    {
        private readonly ILogger<MemoryCacheManager> _logger;
        private readonly ConcurrentDictionary<string, CacheItem> _cache;
        private readonly Timer _cleanupTimer;
        private readonly object _lockObject = new object();
        private bool _disposed = false;

        public MemoryCacheManager(ILogger<MemoryCacheManager> logger)
        {
            _logger = logger;
            _cache = new ConcurrentDictionary<string, CacheItem>();

            // 每5分钟清理一次过期缓存
            _cleanupTimer = new Timer(CleanupExpiredItems, null,
                TimeSpan.FromMinutes(5), TimeSpan.FromMinutes(5));
        }

        /// <summary>
        /// 获取缓存值
        /// </summary>
        public T? Get<T>(string key) where T : class
        {
            if (string.IsNullOrWhiteSpace(key))
                return null;

            try
            {
                if (_cache.TryGetValue(key, out var cacheItem))
                {
                    if (cacheItem.IsExpired)
                    {
                        _cache.TryRemove(key, out _);
                        _logger.LogDebug("缓存项已过期并被移除: {Key}", key);
                        return null;
                    }

                    _logger.LogDebug("缓存命中: {Key}", key);
                    return cacheItem.Value as T;
                }

                _logger.LogDebug("缓存未命中: {Key}", key);
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取缓存时发生错误: {Key}", key);
                return null;
            }
        }

        /// <summary>
        /// 设置缓存值
        /// </summary>
        public void Set<T>(string key, T value, TimeSpan? expiration = null) where T : class
        {
            if (string.IsNullOrWhiteSpace(key) || value == null)
                return;

            try
            {
                var expirationTime = expiration.HasValue
                    ? DateTime.UtcNow.Add(expiration.Value)
                    : DateTime.MaxValue;

                var cacheItem = new CacheItem(value, expirationTime);
                _cache.AddOrUpdate(key, cacheItem, (k, v) => cacheItem);

                _logger.LogDebug("缓存已设置: {Key}, 过期时间: {Expiration}", key, expirationTime);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "设置缓存时发生错误: {Key}", key);
            }
        }

        /// <summary>
        /// 移除缓存
        /// </summary>
        public void Remove(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
                return;

            try
            {
                if (_cache.TryRemove(key, out _))
                {
                    _logger.LogDebug("缓存已移除: {Key}", key);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "移除缓存时发生错误: {Key}", key);
            }
        }

        /// <summary>
        /// 清空所有缓存
        /// </summary>
        public void Clear()
        {
            try
            {
                lock (_lockObject)
                {
                    var count = _cache.Count;
                    _cache.Clear();
                    _logger.LogInformation("已清空所有缓存，共 {Count} 项", count);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "清空缓存时发生错误");
            }
        }

        /// <summary>
        /// 检查缓存是否存在
        /// </summary>
        public bool Exists(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
                return false;

            try
            {
                if (_cache.TryGetValue(key, out var cacheItem))
                {
                    if (cacheItem.IsExpired)
                    {
                        _cache.TryRemove(key, out _);
                        return false;
                    }
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "检查缓存存在性时发生错误: {Key}", key);
                return false;
            }
        }

        /// <summary>
        /// 清理过期项
        /// </summary>
        private void CleanupExpiredItems(object? state)
        {
            try
            {
                var expiredKeys = new List<string>();

                foreach (var kvp in _cache)
                {
                    if (kvp.Value.IsExpired)
                    {
                        expiredKeys.Add(kvp.Key);
                    }
                }

                foreach (var key in expiredKeys)
                {
                    _cache.TryRemove(key, out _);
                }

                if (expiredKeys.Count > 0)
                {
                    _logger.LogDebug("清理了 {Count} 个过期缓存项", expiredKeys.Count);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "清理过期缓存时发生错误");
            }
        }

        /// <summary>
        /// 释放资源
        /// </summary>
        public void Dispose()
        {
            if (!_disposed)
            {
                _cleanupTimer?.Dispose();
                _cache.Clear();
                _disposed = true;
                _logger.LogInformation("缓存管理器已释放");
            }
        }

        /// <summary>
        /// 缓存项
        /// </summary>
        private class CacheItem
        {
            public object Value { get; }
            public DateTime ExpirationTime { get; }
            public bool IsExpired => DateTime.UtcNow > ExpirationTime;

            public CacheItem(object value, DateTime expirationTime)
            {
                Value = value;
                ExpirationTime = expirationTime;
            }
        }
    }
}