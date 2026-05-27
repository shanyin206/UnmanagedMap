using System;
using System.Collections.Generic;
using System.Diagnostics;


namespace HashMapBenchmark
{
    class Program
    {
        static  void Main(string[] args)
        {

            RunTest();
        }

        public static unsafe void RunTest1()
        {
            const int itemCount = 100000;

            // 准备测试数据
            var testKeys = new string[itemCount];
            var testValues = new string[itemCount];
            var random = new Random();

            for (int i = 0; i < itemCount; i++)
            {
                testKeys[i] = $"key_{i.ToString()}";
                testValues[i] = $"value_{i.ToString()}";
            }

            // 测试UnmanagedHashMap插入性能
            var unmanagedMap = new UnmanagedHashMap();
            unmanagedMap.Init(itemCount);

            var sw = Stopwatch.StartNew();
            for (int i = 0; i < itemCount; i++)
            {
                fixed (char* keyPtr = testKeys[i])
                fixed (char* valuePtr = testValues[i])
                {
                    unmanagedMap.Insert(keyPtr, valuePtr);
                }
            }
            sw.Stop();
            Console.WriteLine($"UnmanagedHashMap: 插入{itemCount}项耗时 {sw.ElapsedMilliseconds}ms");
            unmanagedMap.Free();

            // 测试List<KeyValuePair>插入性能
            var managedList = new List<KeyValuePair<string, string>>();
            sw.Restart();
            for (int i = 0; i < itemCount; i++)
            {
                managedList.Add(new KeyValuePair<string, string>(testKeys[i], testValues[i]));
            }
            sw.Stop();
            Console.WriteLine($"List<KeyValuePair>: 插入{itemCount}项耗时 {sw.ElapsedMilliseconds}ms");

            // 测试Dictionary插入性能
            var managedDict = new Dictionary<string, string>();
            sw.Restart();
            for (int i = 0; i < itemCount; i++)
            {
                managedDict.Add(testKeys[i], testValues[i]);
            }
            sw.Stop();
            Console.WriteLine($"Dictionary: 插入{itemCount}项耗时 {sw.ElapsedMilliseconds}ms");
            Console.ReadKey();
        }

        public static unsafe void RunTest()
        {
            const int itemCount = 100000;
            const int lookupCount = 10000;

            // Initialize both data structures
            var unmanagedMap = new UnmanagedHashMap();
            unmanagedMap.Init(itemCount);

            var managedList = new List<KeyValuePair<string, string>>(itemCount);
            var managedDict = new Dictionary<string, string>(itemCount);

            // Prepare test data
            var testKeys = new string[itemCount];
            var testValues = new string[itemCount];
            var random = new Random();

            for (int i = 0; i < itemCount; i++)
            {
                testKeys[i] = $"key_{i.ToString()}";
                testValues[i] = $"value_{i.ToString()}";
            }

            // Populate unmanaged map
            for (int i = 0; i < itemCount; i++)
            {
                fixed (char* keyPtr = testKeys[i])
                fixed (char* valuePtr = testValues[i])
                {
                    unmanagedMap.Insert(keyPtr, valuePtr);
                }
            }

            // Populate managed list and dictionary
            for (int i = 0; i < itemCount; i++)
            {
                managedList.Add(new KeyValuePair<string, string>(testKeys[i], testValues[i]));
                managedDict.Add(testKeys[i], testValues[i]);
            }

            // Prepare lookup keys (mix of existing and non-existing)
            var lookupKeys = new string[lookupCount];
            for (int i = 0; i < lookupCount; i++)
            {
                lookupKeys[i] = testKeys[random.Next(itemCount)]; // 1/3 will be non-existent
            }

            // Test UnmanagedHashMap
            var sw = Stopwatch.StartNew();
            int foundCount = 0;
            for (int i = 0; i < lookupCount; i++)
            {
                fixed (char* keyPtr = lookupKeys[i])
                {
                    try
                    {
                        char* result = unmanagedMap.Get(keyPtr);
                        foundCount++;
                    }
                    catch (KeyNotFoundException)
                    {
                        // Not found - expected for some cases
                    }
                }
            }
            sw.Stop();
            Console.WriteLine($"UnmanagedHashMap: {lookupCount} lookups in {sw.ElapsedMilliseconds}ms ({foundCount} found)");

            // Test List<KeyValuePair>
            sw.Restart();
            foundCount = 0;
            for (int i = 0; i < lookupCount; i++)
            {
                foreach (var item in managedList)
                {
                    if (item.Key == lookupKeys[i])
                    {
                        foundCount++;
                        break;
                    }
                }
            }
            sw.Stop();
            Console.WriteLine($"List<KeyValuePair>: {lookupCount} lookups in {sw.ElapsedMilliseconds}ms ({foundCount} found)");

            // Test Dictionary for reference
            sw.Restart();
            foundCount = 0;
            for (int i = 0; i < lookupCount; i++)
            {
                if (managedDict.TryGetValue(lookupKeys[i], out _))
                {
                    foundCount++;
                }
            }
            sw.Stop();
            Console.WriteLine($"Dictionary: {lookupCount} lookups in {sw.ElapsedMilliseconds}ms ({foundCount} found)");
           
            // Clean up
            unmanagedMap.Free();

        }
    }
}