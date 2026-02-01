using System;
using System.IO;
using OpenCvSharp;
namespace U01121118_CEG755001_Assignment1;

public class Reflect {
    public void Transform(string image) {
        Mat input_image = Cv2.ImRead(image,ImreadModes.Grayscale);
            Mat relected_image = Reflect_YDirection(input_image);
            string folderName  = "Reflect";
            string directoryPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, folderName);
            if(!System.IO.Directory.Exists(directoryPath)) {
                System.IO.Directory.CreateDirectory(directoryPath);
            }
            string filename = System.IO.Path.GetFileNameWithoutExtension(image)+"_reflectd.png";
            string outputpath = System.IO.Path.Combine(directoryPath,filename);
        Cv2.ImWrite(outputpath,relected_image);
    }
    internal Mat Reflect_YDirection(Mat input) {
        int rows = input.Rows; // height of the image
        int cols = input.Cols; // wirdth of the image
        Mat output = new Mat(rows,cols,MatType.CV_8UC1,Scalar.Black); // setting every pixels to black
        // So basically we are making the height as the constant and displacing the wirdth for the reflection.
        for(int y=0;y<rows;y++) {
            for(int x=0;x<cols;x++) {
                int reflectionOnY = rows - 1 - y;
                output.Set<byte>(reflectionOnY,x,input.At<byte>(y,x));
            }
        }
        return output;
    }
}
