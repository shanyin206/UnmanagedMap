// ManagedWrapper.h
#pragma once


#pragma unmanaged
#include "NativeMath.h" 
#pragma managed

namespace Wrapper {
    public ref class MathWrapper {
    public:
        MathWrapper();
        ~MathWrapper();
        !MathWrapper(); 
        int Add(int a, int b);

    private:
        NativeMath* nativeMath; 
    };
}