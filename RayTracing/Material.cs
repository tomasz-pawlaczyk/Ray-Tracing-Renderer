using System;

namespace RayTracing
{
    public sealed class Material : IDisposable
    {
        internal MaterialSafeHandle Handle { get; }
        private bool _disposed;

        private Material(MaterialSafeHandle h)
        {
            Handle = h;
        }

        public static Material CreateLambertian(double r, double g, double b)
        {
            var ptr = NativeMethods.CreateLambertian(r, g, b);
            return new Material(new MaterialSafeHandle(ptr));
        }

        public static Material CreateMetal(double r, double g, double b, double fuzz)
        {
            var ptr = NativeMethods.CreateMetal(r, g, b, fuzz);
            return new Material(new MaterialSafeHandle(ptr));
        }

        public static Material CreateDielectric(double ri)
        {
            var ptr = NativeMethods.CreateDielectric(ri);
            return new Material(new MaterialSafeHandle(ptr));
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                Handle.Dispose();
                _disposed = true;
            }
            GC.SuppressFinalize(this);
        }
    }
}