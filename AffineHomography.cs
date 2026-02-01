using System;
using System.IO;
using OpenCvSharp;

namespace U01121118_CEG755001_Assignment1
{
    public class Affine
    {
        public void Transform(string image, double[,] matrix, string name)
        {
            Mat input = Cv2.ImRead(image, ImreadModes.Grayscale);
            Mat output = ApplyAffine(input, matrix);

            string folderName = "Affine";
            string dirPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, folderName);
            if (!Directory.Exists(dirPath))
                Directory.CreateDirectory(dirPath);

            string filename = Path.GetFileNameWithoutExtension(image) + name + "_affine.png";
            string outPath = Path.Combine(dirPath, filename);
            Cv2.ImWrite(outPath, output);
        }
   private Mat ApplyAffine(Mat input, double[,] matrix)
{
    int width = input.Cols;
    int height = input.Rows;

    // 1. Calculate the 4 corners of the source image
    Point2d[] corners = {
        new Point2d(0, 0),
        new Point2d(width - 1, 0),
        new Point2d(0, height - 1),
        new Point2d(width - 1, height - 1)
    };

    // 2. Determine the bounding box of the transformed image
    double minX = double.MaxValue, minY = double.MaxValue;
    double maxX = double.MinValue, maxY = double.MinValue;

    foreach (var pt in corners)
    {
        // Forward transform: x' = m00*x + m01*y + m02
        double tx = matrix[0, 0] * pt.X + matrix[0, 1] * pt.Y + matrix[0, 2];
        double ty = matrix[1, 0] * pt.X + matrix[1, 1] * pt.Y + matrix[1, 2];

        minX = Math.Min(minX, tx);
        minY = Math.Min(minY, ty);
        maxX = Math.Max(maxX, tx);
        maxY = Math.Max(maxY, ty);
    }

    // Calculate new dimensions
    int outWidth = (int)Math.Ceiling(maxX - minX);
    int outHeight = (int)Math.Ceiling(maxY - minY);

    // Create a black canvas for the result
    Mat output = new Mat(outHeight, outWidth, MatType.CV_8UC1, Scalar.Black);

    // 3. Prepare the Inverse Matrix for Backward Mapping
    // We promote the 2x3 to 3x3 to perform the inversion
    using (Mat M = new Mat(3, 3, MatType.CV_64FC1))
    {
        M.Set(0, 0, matrix[0, 0]); M.Set(0, 1, matrix[0, 1]); M.Set(0, 2, matrix[0, 2]);
        M.Set(1, 0, matrix[1, 0]); M.Set(1, 1, matrix[1, 1]); M.Set(1, 2, matrix[1, 2]);
        M.Set(2, 0, 0.0);           M.Set(2, 1, 0.0);           M.Set(2, 2, 1.0);

        using (Mat MInv = M.Inv())
        {
            var invIndexer = MInv.GetGenericIndexer<double>();

            // 4. Backward Mapping: Loop through EVERY pixel in the NEW image
            for (int y = 0; y < outHeight; y++)
            {
                for (int x = 0; x < outWidth; x++)
                {
                    // Map the current output pixel (x, y) back to the world coordinates
                    double targetX = x + minX;
                    double targetY = y + minY;

                    // Apply the inverse matrix to find where this pixel came from in the source
                    double srcX = invIndexer[0, 0] * targetX + invIndexer[0, 1] * targetY + invIndexer[0, 2];
                    double srcY = invIndexer[1, 0] * targetX + invIndexer[1, 1] * targetY + invIndexer[1, 2];

                    // Nearest neighbor interpolation: round to the nearest whole pixel
                    int ix = (int)Math.Round(srcX);
                    int iy = (int)Math.Round(srcY);

                    // Check if the calculated source pixel actually exists in the original image
                    if (ix >= 0 && ix < width && iy >= 0 && iy < height)
                    {
                        output.Set(y, x, input.At<byte>(iy, ix));
                    }
                }
            }
        }
    }

    return output;
}
    }

    public class Homography
    {
        public void Transform(string image, double[,] matrix, string name)
        {
            Mat input = Cv2.ImRead(image, ImreadModes.Grayscale);
            Mat output = ApplyHomography(input, matrix);

            string folderName = "Homography";
            string dirPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, folderName);
            if (!Directory.Exists(dirPath))
                Directory.CreateDirectory(dirPath);

            string filename = Path.GetFileNameWithoutExtension(image) + name + "_homography.png";
            string outPath = Path.Combine(dirPath, filename);
            Cv2.ImWrite(outPath, output);
        }

        private Mat ApplyHomography(Mat input, double[,] matrix)
        {
            int width = input.Cols;
            int height = input.Rows;

            Point2d[] corners = {
                new Point2d(0,0),
                new Point2d(width-1,0),
                new Point2d(0,height-1),
                new Point2d(width-1,height-1)
            };

            // Transform corners using homography
            Point2d[] transformedCorners = new Point2d[4];
            for (int i = 0; i < 4; i++)
            {
                double x = corners[i].X;
                double y = corners[i].Y;
                double w = matrix[2, 0] * x + matrix[2, 1] * y + matrix[2, 2];
                double tx = (matrix[0, 0] * x + matrix[0, 1] * y + matrix[0, 2]) / w;
                double ty = (matrix[1, 0] * x + matrix[1, 1] * y + matrix[1, 2]) / w;
                transformedCorners[i] = new Point2d(tx, ty);
            }

            // Compute bounding box
            double minX = double.MaxValue, minY = double.MaxValue;
            double maxX = double.MinValue, maxY = double.MinValue;
            foreach (var pt in transformedCorners)
            {
                if (pt.X < minX) minX = pt.X;
                if (pt.Y < minY) minY = pt.Y;
                if (pt.X > maxX) maxX = pt.X;
                if (pt.Y > maxY) maxY = pt.Y;
            }

            int outWidth = (int)Math.Ceiling(maxX - minX + 1);
            int outHeight = (int)Math.Ceiling(maxY - minY + 1);

            Mat output = new Mat(outHeight, outWidth, MatType.CV_8UC1, Scalar.Black);

            // Inverse homography
            Mat H = new Mat(3, 3, MatType.CV_64FC1);
            for (int r = 0; r < 3; r++)
                for (int c = 0; c < 3; c++)
                    H.Set(r, c, matrix[r, c]);

            Mat HInv = new Mat();
            Cv2.Invert(H, HInv, DecompTypes.LU);

            // Backward mapping
            for (int y = 0; y < outHeight; y++)
            {
                for (int x = 0; x < outWidth; x++)
                {
                    double X = HInv.At<double>(0, 0) * (x + minX) +
                               HInv.At<double>(0, 1) * (y + minY) +
                               HInv.At<double>(0, 2);
                    double Y = HInv.At<double>(1, 0) * (x + minX) +
                               HInv.At<double>(1, 1) * (y + minY) +
                               HInv.At<double>(1, 2);
                    double W = HInv.At<double>(2, 0) * (x + minX) +
                               HInv.At<double>(2, 1) * (y + minY) +
                               HInv.At<double>(2, 2);

                    if (Math.Abs(W) < 1e-8) continue;

                    double srcX = X / W;
                    double srcY = Y / W;

                    int ix = (int)Math.Round(srcX);
                    int iy = (int)Math.Round(srcY);

                    if (ix >= 0 && ix < width && iy >= 0 && iy < height)
                        output.Set(y, x, input.At<byte>(iy, ix));
                }
            }

            return output;
        }
    }
}
