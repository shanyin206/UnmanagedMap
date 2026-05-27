# ManualHashMap / UnmanagedHashMap

一个用于**学习目的**的非托管 HashMap 实现（非 C# / 非 GC 环境），自带简易内存池，检索效率对标 .NET `Dictionary<TKey, TValue>`。

---

## 特性

- ✅ **非托管内存管理** —— 无 GC 干扰，内存手动分配与释放
- ✅ **简易内存池** —— 预先分配内存块，减少频繁 malloc/free
- ✅ **高效检索** —— 开放寻址 / 链地址法（根据实现），检索效率与 `Dictionary` 看齐
- ✅ **学习友好** —— 代码简洁，注释清晰，适合理解哈希表底层原理
- ✅ **跨语言风格** —— 适用于 C / C++ / Rust / Zig 等非托管环境

---

## 适用场景

- 学习哈希表数据结构与算法
- 理解非托管内存管理
- 嵌入式或性能敏感场景（无 GC 停顿）
- 作为自定义容器库的基础组件

---

## 性能说明

通过内存池 + 高效的哈希算法，在理想负载因子下，**插入 / 查找 / 删除**的平均时间复杂度为 **O(1)**，实测与 C# `Dictionary<TKey, TValue>` 在同一数量级。

> ⚠️ 注意：本项目为**学习用途**，未经过极端边界测试，生产环境请谨慎使用。

---

## 快速开始（伪代码示例）

```c
// 创建 HashMap（带内存池）
UnmanagedHashMap* map = create_map(1024);

// 插入键值对
insert(map, "key", 123);

// 查找
int* value = find(map, "key");

// 删除
remove(map, "key");

// 释放整个 map（包括内存池）
destroy_map(map);