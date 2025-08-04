using System.Collections.Generic;

namespace Prog7312_IceTask4
{
    public class CustomDictionary<TKey, TValue> where TKey : notnull
    {
        private Dictionary<TKey, TValue> _dictionary = new();

        public bool Add(TKey key, TValue value)
        {
            if (!_dictionary.ContainsKey(key))
            {
                _dictionary.Add(key, value);
                return true;
            }
            else
            {
                return false;
            }
        }

        public void Update(TKey key, TValue value)
        {
            if (_dictionary.ContainsKey(key))
            {
                _dictionary[key] = value;
            }
        }

        public void Remove(TKey key)
        {
            if (_dictionary.ContainsKey(key))
            {
                _dictionary.Remove(key);
            }
        }

        public TValue Get(TKey key)
        {
            return _dictionary.TryGetValue(key, out var value) ? value : default;
        }

        public bool ContainsKey(TKey key)
        {
            return _dictionary.ContainsKey(key);
        }

        public ICollection<KeyValuePair<TKey, TValue>> GetAllItems()
        {
            return _dictionary;
        }
    }
}
