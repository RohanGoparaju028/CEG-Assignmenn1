using System;
using System.IO;
using OpenCvSharp;
namespace U01121118_CEG755001_Assignment1;
public class TransformImage {
    public void Transform(string image) {
        var input_image = Cv2.ImRead(image,ImreadModes.Grayscale);
        var transformed_image = transformImage(input_image);
        string folderName  = "Transform";
            string directoryPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, folderName);
            if(!System.IO.Directory.Exists(directoryPath)) {
                System.IO.Directory.CreateDirectory(directoryPath);
            }
            string filename = System.IO.Path.GetFileNameWithoutExtension(image)+"_transform.png";
            string outputpath = System.IO.Path.Combine(directoryPath,filename);
        Cv2.ImWrite(outputpath,transformed_image);
    }
    public Mat transformImage(Mat input) {
        int height = input.Rows; // height of the image
        int width = input.Cols; // width of the image
        double tx = 300d; // translation along x axis
        double ty = 500d; // translation along y axis
        double thetha = 20d * Math.PI / 180; // converting degree to radians
        double scale_size = 0.5d;
        double cosA = Math.Cos(thetha);
        double sinA = Math.Sin(thetha);
        // We need to declare a matrix that represents rotation,scaling and traslation
        double[,] M = new double[3,3] {
            {cosA*scale_size,sinA*scale_size,tx},
            {-sinA*scale_size,cosA*scale_size,ty},
            {0,0,1}
        };
        int newWidth = width + (int) Math.Ceiling(tx);
        int newHeight = height + (int)Math.Ceiling(ty);
        Mat output = new(newHeight,newWidth,MatType.CV_8UC1,Scalar.Black);
        // Applying inverse Mapping
        double det = M[0,0]*M[1,1] - M[0,1]*M[1,0];
        double inv00 =  M[1,1] / det;
        double inv01 = -M[0,1] / det;
        double inv10 = -M[1,0] / det;
        double inv11 =  M[0,0] / det;
        double inv02 = -(inv00*M[0,2] + inv01*M[1,2]);
        double inv12 = -(inv10*M[0,2] + inv11*M[1,2]);
        for(int y=0;y<newHeight;y++) {
            for(int x=0;x<newWidth;x++) {
                double srcX = inv00 * x + inv01*y + inv02;
                double srcY = inv10 * x + inv11*y + inv12;
                int ix = (int)Math.Round(srcX);
                int iy = (int)Math.Round(srcY);
                if(ix >= 0 && ix < width && iy >=0 && iy < height) {
                    output.Set(y,x,input.Get<byte>(iy,ix));
                }
            }
        }
        return output;
    }
}
