using System;
using System.IO;
using OpenCvSharp;
namespace U01121118_CEG755001_Assignment1;
public class Resize {
      public void Transform(string image,int height,int wirdth) {
          // Converting the color image passed to us to gray scale for easier computations
          var grayScaleImage = Cv2.ImRead(image,ImreadModes.Grayscale);
          var resized_image = ApplyingResizing(grayScaleImage,height,wirdth);
          string folderName  = "Resize";
            string directoryPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, folderName);
            if(!System.IO.Directory.Exists(directoryPath)) {
                System.IO.Directory.CreateDirectory(directoryPath);
            }
            string filename = System.IO.Path.GetFileNameWithoutExtension(image)+"_resize.png";
            string outputpath = System.IO.Path.Combine(directoryPath,filename);
        Cv2.ImWrite(outputpath,resized_image);

      }
    internal Mat ApplyingResizing(Mat inputImage,int height ,int wirdth) {
        // the parameters height and wirdth are the dimensions of output image
        int input_height = inputImage.Rows;
        int input_wirdth = inputImage.Cols;
       double Sx = (double) wirdth / input_wirdth;
       double Sy = (double) height/input_height;
       Mat input_matrix = Mat.Eye(3,3,MatType.CV_64F);
       // This means that image_matrix is a 3X3 Matrix of double precision
       input_matrix.Set<double>(0,0,Sx);
       input_matrix.Set<double>(1,1,Sy);
       // We are now inverting the Column for backward mapping and it can be
       // done by using the Inv function.
       Mat input_matrix_inv = input_matrix.Inv();
       // Now we need to create another matrix that holds the resized image in that
       // we initialize every pixel to 0 i.e black and since the input image is a gray scale
       // the range for 8 bit unsized integer for the output image is 0-255 i.e gray scale image
       Mat output_matrix =  new Mat(height,wirdth,MatType.CV_8UC1,Scalar.Black);
       for(int y_pixel = 0;y_pixel < height;y_pixel++) {
           for(int x_pixel = 0;x_pixel < wirdth;x_pixel++) {
               Mat homogenous_matrix = new(3,1,MatType.CV_64F);
               homogenous_matrix.Set<double> (0,0,x_pixel);
               homogenous_matrix.Set<double> (1,0,y_pixel);
               homogenous_matrix.Set<double>(2,0,1);
               Mat temp = input_matrix_inv * homogenous_matrix;
               double x_coordinate = temp.At<double>(0,0) / temp.At<double>(2,0);
               double y_coordinate = temp.At<double>(1,0) / temp.At<double>(2,0);
               int ix = (int) Math.Round(x_coordinate);
               int iy = (int) Math.Round(y_coordinate);
               if(ix >= 0 && ix <input_wirdth && iy >= 0 && iy < input_height) {
                   output_matrix.Set(y_pixel,x_pixel,inputImage.At<byte>(iy,ix));
               }
           }
       }
       return output_matrix;
    }
}
