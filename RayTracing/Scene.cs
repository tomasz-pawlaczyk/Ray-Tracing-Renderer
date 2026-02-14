using System;
using System.Runtime.InteropServices;

namespace RayTracing
{
    public sealed class Scene : IDisposable
    {
        private SceneSafeHandle _handle;
        private bool _disposed;

        public Scene()
        {
            var ptr = NativeMethods.CreateScene();
            _handle = new SceneSafeHandle(ptr);
        }

        public void AddSphere(double cx, double cy, double cz, double radius, Material mat)
        {
            if (_disposed) throw new ObjectDisposedException(nameof(Scene));
            if (mat == null) throw new ArgumentNullException(nameof(mat));

            var hittablePtr = NativeMethods.CreateSphere(cx, cy, cz, radius, mat.Handle.DangerousGetHandle());
            using (var h = new HittableSafeHandle(hittablePtr))
            {
                NativeMethods.SceneAddObject(_handle.DangerousGetHandle(), h.DangerousGetHandle());
            }
        }

        public struct CameraSettings
        {
            public double AspectRatio;
            public int ImageWidth;
            public int SamplesPerPixel;
            public int MaxDepth;

            public double VFov;
            public (double X, double Y, double Z) LookFrom;
            public (double X, double Y, double Z) LookAt;
            public (double X, double Y, double Z) Vup;

            public double DefocusAngle;
            public double FocusDistance;
        }

        public unsafe void Render(CameraSettings settings, Action<int, ReadOnlySpan<byte>> callback)
        {
            if (_disposed) throw new ObjectDisposedException(nameof(Scene));
            if (callback == null) throw new ArgumentNullException(nameof(callback));

            NativeMethods.CameraConfig cfg = new NativeMethods.CameraConfig
            {
                aspect_ratio = settings.AspectRatio,
                image_width = settings.ImageWidth,
                samples_per_pixel = settings.SamplesPerPixel,
                max_depth = settings.MaxDepth,
                vfov = settings.VFov,
                lookfrom_x = settings.LookFrom.X,
                lookfrom_y = settings.LookFrom.Y,
                lookfrom_z = settings.LookFrom.Z,
                lookat_x = settings.LookAt.X,
                lookat_y = settings.LookAt.Y,
                lookat_z = settings.LookAt.Z,
                vup_x = settings.Vup.X,
                vup_y = settings.Vup.Y,
                vup_z = settings.Vup.Z,
                defocus_angle = settings.DefocusAngle,
                focus_dist = settings.FocusDistance
            };

            int width = settings.ImageWidth;
            int height = Math.Max(1, (int)(width / settings.AspectRatio));
            int bufferSize = width * height * 4;

            IntPtr buffer = Marshal.AllocHGlobal(bufferSize);
            try
            {
                NativeMethods.RenderCallback nativeCb = (samples, bufPtr) =>
                {
                    var span = new ReadOnlySpan<byte>(bufPtr, bufferSize);
                    callback(samples, span);
                };

                var handle = GCHandle.Alloc(nativeCb);
                try
                {
                    NativeMethods.RenderScene(cfg, _handle.DangerousGetHandle(), buffer, nativeCb);
                }
                finally
                {
                    handle.Free();
                    GC.KeepAlive(nativeCb);
                }
            }
            finally
            {
                Marshal.FreeHGlobal(buffer);
            }
        }

        public static int SavePng(string path, ReadOnlySpan<byte> rgbaBuffer, int width, int height)
        {
            if (string.IsNullOrEmpty(path)) throw new ArgumentNullException(nameof(path));
            if (rgbaBuffer.Length < width * height * 4) throw new ArgumentException("Buffer too small");

            IntPtr buf = Marshal.AllocHGlobal(rgbaBuffer.Length);
            try
            {
                unsafe
                {
                    fixed (byte* psrc = rgbaBuffer)
                    {
                        Buffer.MemoryCopy(psrc, (void*)buf, rgbaBuffer.Length, rgbaBuffer.Length);
                    }
                }

                return NativeMethods.SavePng(path, buf, width, height);
            }
            finally
            {
                Marshal.FreeHGlobal(buf);
            }
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                _handle.Dispose();
                _disposed = true;
            }
            GC.SuppressFinalize(this);
        }
    }
}
