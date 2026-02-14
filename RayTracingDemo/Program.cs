using System;
using System.Diagnostics;
using RayTracing;
using Windowing;

namespace RayTracingDemo;

class Program
{
    static void Main(string[] args)
    {
        const int imageWidth = 400;
        const double aspect = 16.0 / 9.0;
        const int samples = 50; 
        const int maxDepth = 10;
        
        // to chyba nie musze sprawdzac ale dodalem jakby co
        static double Distance(double x1, double z1, double x2, double z2)
        {
            double dx = x1 - x2;
            double dz = z1 - z2;
            return Math.Sqrt(dx * dx + dz * dz);
        }


        Viewer.Show(imageWidth, (int)(imageWidth / aspect), "RayTracing Demo - Live", (IWindowUpdate updater) =>
        {
            try
            {
                using var scene = new Scene();

                using var groundMat = Material.CreateLambertian(0.5, 0.5, 0.5);
                scene.AddSphere(0, -1000.5, -1, 1000, groundMat);

                using var centerMat = Material.CreateLambertian(0.1, 0.2, 0.5);
                scene.AddSphere(0, 0.5, -1, 0.5, centerMat);

                using var leftMat = Material.CreateDielectric(1.5);
                scene.AddSphere(-1.0, 0.5, -1, 0.5, leftMat);

                using var rightMat = Material.CreateMetal(0.8, 0.6, 0.2, 0.0);
                scene.AddSphere(1.0, 0.5, -1, 0.5, rightMat);
                
                var rand = new Random(120);

                for (int i = 0; i < 70; i++)
                {
                    double x = -5.0 + rand.NextDouble() * 10.0;
                    double z = -4.0 + rand.NextDouble() * 7.0;
                    
                    double y = 0.15 + rand.NextDouble() * 0.15;
                    
                    bool tooClose =
                        Distance(x, z, 0.0, -1.0) < 0.9 ||   // środkowa
                        Distance(x, z, -1.0, -1.0) < 0.9 ||  // lewa
                        Distance(x, z, 1.0, -1.0) < 0.9;     // prawa

                    if (tooClose)
                        continue;

                    double r = rand.NextDouble();
                    double g = rand.NextDouble();
                    double b = rand.NextDouble();

                    using var mat = Material.CreateLambertian(r, g, b);
                    scene.AddSphere(x, y, z, 0.2, mat);
                }

                
                var cam = new Scene.CameraSettings
                {
                    AspectRatio = aspect,
                    ImageWidth = imageWidth,
                    SamplesPerPixel = samples,
                    MaxDepth = maxDepth,
                    VFov = 40.0,
                    LookFrom = (X: 3.0, Y: 3.0, Z: 2.0),
                    LookAt = (X: 0.0, Y: 0.5, Z: -1.0),
                    Vup = (X: 0.0, Y: 1.0, Z: 0.0),
                    DefocusAngle = 0.0,
                    FocusDistance = 3.0
                };

                int width = cam.ImageWidth;
                int height = Math.Max(1, (int)(width / cam.AspectRatio));
                int bufferSize = width * height * 4;

                byte[] latest = new byte[bufferSize];

                var sw = Stopwatch.StartNew();

                void OnFrame(int samplesCompleted, ReadOnlySpan<byte> data)
                {
                    data.CopyTo(latest);

                    updater.UpdateImage(new ReadOnlySpan<byte>(latest));
                    updater.UpdateStatus($"Samples: {samplesCompleted}  Elapsed: {sw.Elapsed.TotalSeconds:F1}s");
                }
                
                scene.Render(cam, (samplesCompleted, span) => OnFrame(samplesCompleted, span));

                var outPath = "output.png";
                int res = Scene.SavePng(outPath, new ReadOnlySpan<byte>(latest), width, height);
                updater.UpdateStatus($"Done. Saved {outPath} (stbi result {res}). Elapsed: {sw.Elapsed.TotalSeconds:F1}s");

                while (!updater.IsClosed)
                {
                    System.Threading.Thread.Sleep(100);
                }
            }
            catch (Exception ex)
            {
                updater.UpdateStatus($"Error: {ex.Message}");
                Console.WriteLine($"Exception in render loop: {ex}");
            }
        });
    }
}
