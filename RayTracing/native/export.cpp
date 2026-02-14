#include "rtweekend.h"
#include "hittable_list.h"
#include "material.h"
#include "sphere.h"
#include "color.h"
#include "camera.h"
#include <vector>
#include <cstring>
#include <memory>
#include <cstdint>
#include <iostream>

#define STB_IMAGE_WRITE_IMPLEMENTATION
#include "external/stb_image_write.h"

#if defined(_WIN32)
  #define EXPORT __declspec(dllexport)
#else
  #define EXPORT __attribute__((visibility("default")))
#endif

extern "C" {

typedef struct CameraConfig {
    double aspect_ratio;
    int    image_width;
    int    samples_per_pixel;
    int    max_depth;

    double vfov;
    double lookfrom_x;
    double lookfrom_y;
    double lookfrom_z;
    double lookat_x;
    double lookat_y;
    double lookat_z;
    double vup_x;
    double vup_y;
    double vup_z;

    double defocus_angle;
    double focus_dist;
} CameraConfig;

using SceneHandle = hittable_list*;
using HittableSharedPtr = std::shared_ptr<hittable>;
using MaterialSharedPtr = std::shared_ptr<material>;
using HittableHandle = HittableSharedPtr*;
using MaterialHandle = MaterialSharedPtr*;

typedef void (*RenderCallback)(int samples, uint8_t* buffer);

// eksporcik
    
EXPORT SceneHandle CreateScene() {
    return new hittable_list();
}

EXPORT void DestroyScene(SceneHandle scene) {
    if (scene) {
        delete scene;
    }
}

EXPORT MaterialHandle CreateLambertian(double r, double g, double b) {
    auto ptr = new MaterialSharedPtr(std::make_shared<lambertian>(color(r, g, b)));
    return ptr;
}

EXPORT MaterialHandle CreateMetal(double r, double g, double b, double fuzz) {
    auto ptr = new MaterialSharedPtr(std::make_shared<metal>(color(r,g,b), fuzz));
    return ptr;
}

EXPORT MaterialHandle CreateDielectric(double refraction_index) {
    auto ptr = new MaterialSharedPtr(std::make_shared<dielectric>(refraction_index));
    return ptr;
}

EXPORT void DestroyMaterial(MaterialHandle mat) {
    if (mat) {
        delete mat;
    }
}

EXPORT HittableHandle CreateSphere(double cx, double cy, double cz, double radius, MaterialHandle mat) {
    if (!mat) return nullptr;
    MaterialSharedPtr material = *mat;
    auto sph = std::make_shared<sphere>(point3(cx,cy,cz), radius, material);
    auto ptr = new HittableSharedPtr(sph);
    return ptr;
}

EXPORT void DestroyHittable(HittableHandle h) {
    if (h) {
        delete h;
    }
}

EXPORT void SceneAddObject(SceneHandle scene, HittableHandle obj) {
    if (!scene || !obj) return;
    scene->add(*obj);
}

    EXPORT void RenderScene(CameraConfig config, SceneHandle scene, uint8_t* buffer, RenderCallback callback) {
    if (!scene || !buffer) return;

    camera cam;

    cam.aspect_ratio = config.aspect_ratio;
    cam.image_width = config.image_width;
    cam.samples_per_pixel = config.samples_per_pixel;
    cam.max_depth = config.max_depth;

    cam.vfov = config.vfov;
    cam.lookfrom = point3(config.lookfrom_x, config.lookfrom_y, config.lookfrom_z);
    cam.lookat   = point3(config.lookat_x,   config.lookat_y,   config.lookat_z);
    cam.vup      = vec3(config.vup_x, config.vup_y, config.vup_z);

    cam.defocus_angle = config.defocus_angle;
    cam.focus_dist = config.focus_dist;
    cam.render(*scene, buffer, callback);
}

EXPORT int SavePng(const char* path, const uint8_t* buffer, int width, int height) {
    if (!path || !buffer || width <= 0 || height <= 0) return 0;
    int stride = width * 4;
    return stbi_write_png(path, width, height, 4, buffer, stride);
}

} 
