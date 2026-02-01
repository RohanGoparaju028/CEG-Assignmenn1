using System;
using System.IO;
using OpenCvSharp;
namespace U01121118_CEG755001_Assignment1;
public class Program {
    static void Main() {
        // In the assignment we have 3 images that we need to work on,should have
        // a png or jpg file and I am going with the png extenstions and I put them
        // in a list and sends the image as a sequence
        List<string> input_image = new List<string>() {"Image1.png","Image2.png","Image3.png"};
        // Question 1
        Resize resize = new();
        Reflect reflect = new();
        Rotate rotate = new();
        Shear shear  = new();
        TransformImage transform = new();
        Affine aff = new();
        Homography h = new();
        double[,] mat1 = new double[,] {
            {1,0.4,0.4},
            {0.1,1,0.3},
            {0,0,1}
        };
        double[,] mat2 = new double[,] {
            {2.1,-3.5,-0.1},
            {-0.3,0.7,0.3},
            {0,0,1}
        };
        double[,] mat3 = new double[,] {
            {0.8,0.2,0.3},
            {-0.1,0.9,-0.1},
            {.0005,-0.0005,1}
        };
        double[,] mat4 = new double[,] {
            {29.25,13.95,20.25},
            {4.95,35.55,9.45},
            {0.045,0.09,45}
        };
        foreach(var image in input_image) {
            // Transform is a method in Resize(this method is stored in Resize.cs)
            // allows to resize the provided image.
            // The transform takes 3 parameters:-
            // 1) Image that we need to transform
            // 2) An integer called height
            // 3) An integer called wirdth
            // we are converting the image of original_heigh X orignal_wirdth to provided integer
            // values
            resize.Transform(image,1080,1920);
            //Question 2
            //Reflection in an image transform is bassically mirrioring the image
            // along an axis. In the assignment we are asked to reflect the image along y axis
            reflect.Transform(image);
            // Question 3
            // Rotation makes the image transformed with an angle. In the assignment
            // we are rotated with an angle of 30 degrees
            rotate.Transform(image);
            //Question 4
            shear.Transform(image,0.5);
            //Question 5
            transform.Transform(image);
            //Question 6
            aff.Transform(image,mat1,"_mat1");
            aff.Transform(image,mat2,"_mat2");
            h.Transform(image,mat3,"_mat3");
            h.Transform(image,mat4,"_mat4");
        }
    }
}
