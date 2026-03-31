using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_42_ADV_1
{
    internal class Cache<TKey, TValue>: CacheItem<TValue>
    {
        private readonly Dictionary<TKey, CacheItem<TValue>> _storage = new();
        private readonly TimeSpan _expirationTime;

        public Cache(TimeSpan expirationTime)
        {
            _expirationTime = expirationTime;
        }

        public void Add(TKey key, TValue value)
        {
            _storage[key] = new CacheItem<TValue>
            {
                Value = value,
                CreatedAt = DateTime.Now
            };
        }

        public bool Contains(TKey key)
        {
            if (!_storage.ContainsKey(key)) return false;
            if (DateTime.Now - _storage[key].CreatedAt > _expirationTime)
            {
                _storage.Remove(key);
                return false;
            }

            return true;
        }

        public TValue Get(TKey key)
        {
            if (Contains(key))
            {
                return _storage[key].Value;
            }

            return default;
        }

        public bool Remove(TKey key)
        {
            return _storage.Remove(key);
        }
    }
}
