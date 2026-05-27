
// ManagedWrapper.cpp
#include "ManagedWrapper.h"

// 非托管原生 C++ 函数（可选）
#pragma unmanaged
void NativeHelper() {
    // 纯原生代码（无 CLR 开销）
}
#pragma managed

// 托管成员函数实现
namespace Wrapper {
    MathWrapper::MathWrapper() {
        nativeMath = new NativeMath();  // 调用原生 new
    }

    MathWrapper::~MathWrapper() {       // Dispose() 调用时执行
        delete nativeMath;
    }

    MathWrapper::!MathWrapper() {       // Finalizer（备用清理）
        if (nativeMath) delete nativeMath;
    }

    int MathWrapper::Add(int a, int b) {
        // 可混合调用非托管代码
        return nativeMath->Add(a, b);
    }
}