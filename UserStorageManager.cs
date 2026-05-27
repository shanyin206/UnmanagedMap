using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

public unsafe struct UserStorage
{
    public UnmanagedHashMap* keyValues;
    public long upTime;
    public int keyValueCount;
    public int maxKeyValues;
}

public unsafe struct KeyValuePair
{
    public char* key;
    public char* value;
    public int hashCode;
    public int keyLength;
    public int next;
    public int padding;
}

public unsafe struct UnmanagedHashMap
{
    private StringPool _stringPool;
    private KeyValuePair* _buckets;
    private int* _hashList;
    private int _capacity;
    private int _count;
    private const float LoadFactor = 0.72f;

    public void Init(int initialCapacity)
    {
        
        _capacity = GetPrime(initialCapacity);
        _stringPool.init(1024*1024);
        int elementSize = sizeof(KeyValuePair);
        _buckets = (KeyValuePair*)Marshal.AllocHGlobal(_capacity * elementSize);
        _hashList = (int*)Marshal.AllocHGlobal(_capacity * sizeof(int));
        _count = 0;

        // Initialize all buckets
        for (int i = 0; i < _capacity; i++)
        {
            _buckets[i].key = null;
            _buckets[i].value = null;
            _buckets[i].keyLength = 0;
            _buckets[i].next = -1;
            _buckets[i].hashCode = 0;
            _hashList[i] = -1;
        }
    }

    public bool Insert(char* key, char* value)
    {
        if (key == null || value == null) return false;

        if (_count >= _capacity * LoadFactor)
            return false;

        int valueLen = StringLength(value);

        int keyLen = StringLength(key);
        if (keyLen == 0) return false;

        int hashCode = GetHashCode(key) & 0x7FFFFFFF;

        int targetIndex = hashCode % _capacity;

        for (int i = _hashList[targetIndex]; i >= 0; i = _buckets[i].next)
        {
            if (hashCode == _buckets[i].hashCode &&
                _buckets[i].keyLength == keyLen &&
                CompareStrings(_buckets[i].key, key, keyLen))
            {
                return false;
            }
        }

        int freeIndex = _count;

        _buckets[freeIndex].key = _stringPool.AllocString(key, keyLen);
        _buckets[freeIndex].value = _stringPool.AllocString(value, valueLen);
        
        // 检查分配是否成功
        if (_buckets[freeIndex].key == null || _buckets[freeIndex].value == null)
            return false;
        
        _buckets[freeIndex].keyLength = keyLen;
        _buckets[freeIndex].hashCode = hashCode;
        _buckets[freeIndex].next = _hashList[targetIndex];
        _hashList[targetIndex] = freeIndex;

        _count++;
        return true;
    }

    private int StringLength(char* str)
    {
        if (str == null) return 0;
        int len = 0;
        while (str[len] != '\0') len++;
        return len;
    }

    private unsafe void CopyString(char* src, char* dest, int length)
    {
        if (length == 0) return;

        int longs = length / 4;
        long* srcLong = (long*)src;
        long* destLong = (long*)dest;

        for (int i = 0; i < longs; i++)
        {
            destLong[i] = srcLong[i];
        }
        int remainder = length % 4;
        if (remainder > 0)
        {
            for (int i = 0; i < remainder; i++)
            {
                dest[longs * 4 + i] = src[longs * 4 + i];
            }
        }
    }

    unsafe bool CompareStrings(char* a, char* b, int len)
    {
        if (a == b) return true;
        if (a == null || b == null) return false;
        if (len <= 0) return len == 0;

        int i = 0;
        if (len >= 4)
        {
            for (; i <= len - 4; i += 4)
            {
                if (*(long*)(a + i) != *(long*)(b + i))
                    return false;
            }
        }


        for (; i < len; i++)
        {
            if (a[i] != b[i])
                return false;
        }

        return true;
    }

    public int GetPrime(int min)
    {
        int[] primes = {
            3, 7, 11, 17, 23, 29, 37, 47, 59, 71, 89, 107, 131, 163, 197, 239, 293, 353, 431, 521, 631, 761, 919,
            1103, 1327, 1597, 1931, 2333, 2801, 3371, 4049, 4861, 5839, 7013, 8419, 10103, 12143, 14591, 17519,
            21023, 25229, 30293, 36353, 43627, 52361, 62851, 75431, 90523, 108631, 130363, 156437, 187751, 225307,
            270371, 324449, 389357, 467237, 560689, 672827, 807403, 968897, 1162687, 1395263, 1674319, 2009191,
            2411033, 2893249, 3471899, 4166287, 4999559, 5999471, 7199369
        };

        foreach (int prime in primes)
        {
            if (prime >= min) return prime;
        }

        for (int i = min | 1; i < int.MaxValue; i += 2)
        {
            if (IsPrime(i)) return i;
        }

        return min;
    }

    public bool IsPrime(int number)
    {
        if (number < 2) return false;
        if (number % 2 == 0) return number == 2;

        int boundary = (int)Math.Sqrt(number);
        for (int i = 3; i <= boundary; i += 2)
        {
            if (number % i == 0) return false;
        }

        return true;
    }



    public void Free()
    {
        // ✅ 先释放 StringPool（它管理所有字符串内存）
        _stringPool.Free();
        
        // ✅ 释放 buckets 数组
        if (_buckets != null)
        {
            // 注意：不要再循环释放每个 key/value 了！
            // 因为内存由 StringPool 统一管理
            Marshal.FreeHGlobal((IntPtr)_buckets);
            _buckets = null;
        }
        
        // ✅ 释放 hashList
        if (_hashList != null)
        {
            Marshal.FreeHGlobal((IntPtr)_hashList);
            _hashList = null;
        }
        
        _capacity = 0;
        _count = 0;
    }

    public char* Get(char* key)
    {
        if (key == null) return null;

        int keyLen = StringLength(key);
        if (keyLen == 0) return null;

        int hashCode = GetHashCode(key) & 0x7FFFFFFF;
        int targetIndex = hashCode % _capacity;

        for (int i = _hashList[targetIndex]; i >= 0; i = _buckets[i].next)
        {
            if (_buckets[i].hashCode == hashCode && _buckets[i].keyLength == keyLen)
            {
                if (CompareStrings(_buckets[i].key, key, keyLen))
                {
                    return _buckets[i].value;
                }
            }
        }

        return null;
    }

    public unsafe int GetHashCode(char* value)
    {
        int hash1 = 5381;
        int hash2 = hash1;
        int c;
        char* s = value;
        while ((c = s[0]) != 0)
        {
            hash1 = ((hash1 << 5) + hash1) ^ c;
            c = s[1];
            if (c == 0)
                break;
            hash2 = ((hash2 << 5) + hash2) ^ c;
            s += 2;
        }
        return hash1 + (hash2 * 1566083941);

    }

    bool IsInCache(KeyValuePair* ptr)
    {
        const int CACHE_LINE = 64;
        long addr = (long)ptr;
        return (addr & (CACHE_LINE - 1)) < CACHE_LINE - sizeof(KeyValuePair);
    }

    public unsafe class UserStorageManager : IDisposable
    {
        private System.Collections.Concurrent.ConcurrentDictionary<int, IntPtr> _userStorages;

        public UserStorageManager()
        {
            _userStorages = new System.Collections.Concurrent.ConcurrentDictionary<int, IntPtr>();
        }

        public bool CreateStorageForUser(int userId, int maxKeyValues)
        {
            if (maxKeyValues <= 0) return false;

            try
            {
                IntPtr storagePtr = Marshal.AllocHGlobal(sizeof(UserStorage));

                UserStorage* storage = (UserStorage*)storagePtr.ToPointer();

                storage->keyValues = (UnmanagedHashMap*)Marshal.AllocHGlobal(sizeof(UnmanagedHashMap));
                storage->keyValues->Init(maxKeyValues);
                storage->upTime = DateTime.UtcNow.Ticks;
                storage->keyValueCount = 0;
                storage->maxKeyValues = maxKeyValues;

                return _userStorages.TryAdd(userId, storagePtr);
            }
            catch
            {
                return false;
            }
        }

        public UserStorage* GetUserStorage(int userId)
        {
            if (_userStorages.TryGetValue(userId, out IntPtr ptr))
            {
                return (UserStorage*)ptr.ToPointer();
            }
            return null;
        }

        public unsafe string GetValue(int userId, string key)
        {
            UserStorage* storage = GetUserStorage(userId);
            if (storage == null || storage->keyValues == null)
                return null;

            fixed (char* k = key)
            {
                char* valuePtr = storage->keyValues->Get(k);
                if (valuePtr == null)
                    return null;
                return new string(valuePtr);
            }
        }

        public unsafe bool AddKeyValue(int userId, string key, string value)
        {
            var storage = GetUserStorage(userId);
            if (storage == null || storage->keyValues == null)
                return false;

            if (storage->keyValueCount >= storage->maxKeyValues)
                return false;

            try
            {
                fixed (char* k = key, v = value)
                {
                    if (storage->keyValues->Insert(k, v))
                    {
                        storage->keyValueCount++;
                        return true;
                    }
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }

        public unsafe int GetKeyValueCount(int userId)
        {
            var storage = GetUserStorage(userId);
            return storage != null ? storage->keyValueCount : 0;
        }

        public void Dispose()
        {
            foreach (var kvp in _userStorages)
            {
                FreeUserStorage(kvp.Value);
            }
            _userStorages.Clear();
        }

        private unsafe void FreeUserStorage(IntPtr storagePtr)
        {
            UserStorage* storage = (UserStorage*)storagePtr.ToPointer();

           

            if (storage->keyValues != null)
            {
                storage->keyValues->Free();
                Marshal.FreeHGlobal((IntPtr)storage->keyValues);
            }
          
            Marshal.FreeHGlobal(storagePtr);
        }
    }
}
