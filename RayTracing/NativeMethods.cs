using System;
using System.Runtime.InteropServices;

namespace RayTracing
{
    // staralem sie podzielic pliki zeby nie było wszystko w jednym
    // wydaje mi sie ze polecenie to dopuszczalo bo bylo *.cs
    internal static partial class NativeMethods
    {
        private const string LibName = "rt";

        [StructLayout(LayoutKind.Sequential)]
        internal struct CameraConfig
        {
            public double aspect_ratio;
            public int image_width;
            public int samples_per_pixel;
            public int max_depth;

            public double vfov;
            public double lookfrom_x;
            public double lookfrom_y;
            public double lookfrom_z;
            public double lookat_x;
            public double lookat_y;
            public double lookat_z;
            public double vup_x;
            public double vup_y;
            public double vup_z;

            public double defocus_angle;
            public double focus_dist;
        }

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        internal unsafe delegate void RenderCallback(int samples, byte* buffer);

        [LibraryImport(LibName, EntryPoint = "CreateScene")]
        internal static partial IntPtr CreateScene();

        [LibraryImport(LibName, EntryPoint = "DestroyScene")]
        internal static partial void DestroyScene(IntPtr scene);

        [LibraryImport(LibName, EntryPoint = "CreateLambertian")]
        internal static partial IntPtr CreateLambertian(double r, double g, double b);

        [LibraryImport(LibName, EntryPoint = "CreateMetal")]
        internal static partial IntPtr CreateMetal(double r, double g, double b, double fuzz);

        [LibraryImport(LibName, EntryPoint = "CreateDielectric")]
        internal static partial IntPtr CreateDielectric(double refraction_index);

        [LibraryImport(LibName, EntryPoint = "DestroyMaterial")]
        internal static partial void DestroyMaterial(IntPtr mat);

        [LibraryImport(LibName, EntryPoint = "CreateSphere")]
        internal static partial IntPtr CreateSphere(double cx, double cy, double cz, double radius, IntPtr matHandle);

        [LibraryImport(LibName, EntryPoint = "DestroyHittable")]
        internal static partial void DestroyHittable(IntPtr hittableHandle);

        [LibraryImport(LibName, EntryPoint = "SceneAddObject")]
        internal static partial void SceneAddObject(IntPtr scene, IntPtr hittableHandle);

        [LibraryImport(LibName, EntryPoint = "RenderScene")]
        internal static partial void RenderScene(CameraConfig config, IntPtr scene, IntPtr buffer, RenderCallback callback);

        [LibraryImport(LibName, EntryPoint = "SavePng", StringMarshalling = StringMarshalling.Utf8)]
        internal static partial int SavePng([MarshalAs(UnmanagedType.LPUTF8Str)] string path, IntPtr buffer, int width, int height);
    }
}
