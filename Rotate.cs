using System;
using System.IO;
using OpenCvSharp;
namespace U01121118_CEG755001_Assignment1;
public class Rotate {
    public void Transform(string image) {
        Mat input_Image  = Cv2.ImRead(image,ImreadModes.Grayscale);
        Mat rotated_image = RotateImage(input_Image,30);
        string folderName  = "Rotate";
            string directoryPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, folderName);
            if(!System.IO.Directory.Exists(directoryPath)) {
                System.IO.Directory.CreateDirectory(directoryPath);
            }
            string filename = System.IO.Path.GetFileNameWithoutExtension(image)+"_rotated.png";
            string outputpath = System.IO.Path.Combine(directoryPath,filename);
        Cv2.ImWrite(outputpath,rotated_image);

    }
    internal Mat RotateImage(Mat input_Image,double angleDegree) {
        int height = input_Image.Rows;
        int width = input_Image.Cols;
        double theta = -angleDegree * Math.PI / 180.0; // Converting degree to radians
        double cosA = Math.Cos(theta);
        double sinA = Math.Sin(theta);
        // If we rotate the image in a clock wise or anticlock wise the image is
        // moving out of scope thus making the 2/3 of the image out of bound to
        // deal with that I am finding the new width and height for the new rotated image
        int rotated_width = (int)(Math.Abs(width*cosA)+ Math.Abs(height*sinA));
        int rotated_height = (int)(Math.Abs(width*sinA) + Math.Abs(height*cosA));
        Mat output = new(rotated_height,rotated_width,MatType.CV_8UC1,Scalar.Black);
        int x_coord = width/2;
        int y_coord = height/2;
        int x_new_coord = rotated_width / 2;
        int y_new_coord = rotated_height / 2;
        for(int y=0;y<rotated_height;y++) {
            for(int x = 0;x<rotated_width;x++) {
                // First we need to translate the center (for overall image)
                double temp_x = x - x_new_coord;
                double temp_y = y - y_new_coord;
                // Now we perform clockwise rotation
                double srcX = cosA*temp_x - sinA*temp_y + x_coord;
                double srcY = sinA*temp_x + cosA*temp_y + y_coord;
                int ix = (int)Math.Round(srcX);
                int iy = (int)Math.Round(srcY);
                if(ix >= 0 && ix < width && iy>=0 && iy < height) {
                    output.Set<byte>(y,x,input_Image.At<byte>(iy,ix));
                }
            }
        }
        return output;
    }
}
