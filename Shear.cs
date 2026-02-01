using System;
using System.IO;
using OpenCvSharp;
namespace U01121118_CEG755001_Assignment1;

public class Shear {
    public void Transform(string image, double shearFactor) {
        // Reading the  image in grayscale
        Mat input = Cv2.ImRead(image, ImreadModes.Grayscale);
        int rows = input.Rows;
        int cols = input.Cols;

        // Calculating the  new width so that the full image is present after shearing.
        //It can be done by using the formula  New Width = Original Width + (shearfactor * Height)
        int newWidth = cols + (int)(shearFactor * rows);
        Mat output = new Mat(rows, newWidth, MatType.CV_8UC1, Scalar.Black);

        for (int y = 0; y < rows; y++) {
            for (int x = 0; x < newWidth; x++) {
                // Backward mapping
                double sourceX = x - (shearFactor * y);

                int ix = (int)Math.Round(sourceX);
                if (ix >= 0 && ix < cols) {
                    output.Set<byte>(y, x, input.At<byte>(y, ix));
                }
            }
        }
         string folderName  = "Shear";
            string directoryPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, folderName);
            if(!System.IO.Directory.Exists(directoryPath)) {
                System.IO.Directory.CreateDirectory(directoryPath);
            }
            string filename = System.IO.Path.GetFileNameWithoutExtension(image)+"_shear.png";
            string outputpath = System.IO.Path.Combine(directoryPath,filename);
        Cv2.ImWrite(outputpath,output);

    }
}
