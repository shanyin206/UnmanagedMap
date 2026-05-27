using System;
using System.Runtime.InteropServices;

public unsafe struct StringPool
{
    private byte* _buffer;     // 专门放 key/value 的大内存块
    private long _used;        // 当前使用量
    private long _capacity;    // 总容量
    
    public void init(long initialCapacity)
    {
        _buffer = (byte*)Marshal.AllocHGlobal((IntPtr)initialCapacity);
        _capacity = initialCapacity;
        _used = 0;
    }

    public char* AllocString(char* src, int length)
    {
        int size = (length + 1) * sizeof(char);
        
        // ✅ 确保 _used 始终是 8 的倍数
        long alignment = _used & 7;  // 检查低位 3 位
        if (alignment != 0)
        {
            long padding = 8 - alignment;
            _used += padding;
        }
        
        if (_used + size > _capacity)
            return null;
        
        char* ptr = (char*)(_buffer + _used);
        
        // 复制字符串
        for (int i = 0; i < length; i++)
            ptr[i] = src[i];
        ptr[length] = '\0';
        
        _used += size;
        return ptr;
    }
    
    private void Expand()
    {
        long newCapacity = Math.Max(1024, _capacity * 2);
        byte* newBuffer = (byte*)Marshal.AllocHGlobal((IntPtr)newCapacity);
        
        if (_buffer != null)
        {
            Buffer.MemoryCopy(_buffer, newBuffer, newCapacity, _used);
            Marshal.FreeHGlobal((IntPtr)_buffer);
        }
        
        _buffer = newBuffer;
        _capacity = newCapacity;
    }
    
    public void ShrinkIfNeeded()
    {
        // 如果使用率低于 30%，缩小内存
        if (_used < _capacity * 0.3 && _capacity > 1024)
        {
            long newCapacity = Math.Max(1024, _used * 2);
            byte* newBuffer = (byte*)Marshal.AllocHGlobal((IntPtr)newCapacity);
            Buffer.MemoryCopy(_buffer, newBuffer, newCapacity, _used);
            Marshal.FreeHGlobal((IntPtr)_buffer);
            _buffer = newBuffer;
            _capacity = newCapacity;
        }
    }

        public void Free()
    {
        if (_buffer != null)
        {
            Marshal.FreeHGlobal((IntPtr)_buffer);
            _buffer = null;
        }
        _capacity = 0;
        _used = 0;
    }
}