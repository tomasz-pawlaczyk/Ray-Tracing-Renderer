using System;
using Microsoft.Win32.SafeHandles;

namespace RayTracing
{
    internal sealed class SceneSafeHandle : SafeHandleZeroOrMinusOneIsInvalid
    {
        private SceneSafeHandle() : base(true) { }

        public SceneSafeHandle(IntPtr handle) : base(true)
        {
            SetHandle(handle);
        }

        protected override bool ReleaseHandle()
        {
            NativeMethods.DestroyScene(handle);
            return true;
        }
    }

    internal sealed class MaterialSafeHandle : SafeHandleZeroOrMinusOneIsInvalid
    {
        private MaterialSafeHandle() : base(true) { }

        public MaterialSafeHandle(IntPtr handle) : base(true)
        {
            SetHandle(handle);
        }

        protected override bool ReleaseHandle()
        {
            NativeMethods.DestroyMaterial(handle);
            return true;
        }
    }

    internal sealed class HittableSafeHandle : SafeHandleZeroOrMinusOneIsInvalid
    {
        private HittableSafeHandle() : base(true) { }

        public HittableSafeHandle(IntPtr handle) : base(true)
        {
            SetHandle(handle);
        }

        protected override bool ReleaseHandle()
        {
            NativeMethods.DestroyHittable(handle);
            return true;
        }
    }
}