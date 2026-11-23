using DocumentFormat.OpenXml.Spreadsheet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenCvSharp;
using System.Linq.Expressions;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp;

namespace GetESOStatusBasedOnNEMSIS_Code
{
    public static class SignatureValidator
    {
        public static string SaveImage(byte[] imageBytes)
        {
            if (imageBytes == null || imageBytes.Length == 0)
                throw new ArgumentException("Image byte array is empty.");

            string folderPath = @"C:\Temp\NEMSIS_Images";

            Directory.CreateDirectory(folderPath);

            // Detect image format from the bytes
            string extension = ".bin";

            if (imageBytes.Length >= 8 &&
                imageBytes[0] == 0x89 &&
                imageBytes[1] == 0x50 &&
                imageBytes[2] == 0x4E &&
                imageBytes[3] == 0x47)
            {
                extension = ".png";
            }
            else if (imageBytes.Length >= 3 &&
                     imageBytes[0] == 0xFF &&
                     imageBytes[1] == 0xD8 &&
                     imageBytes[2] == 0xFF)
            {
                extension = ".jpg";
            }
            else if (imageBytes.Length >= 4 &&
                     imageBytes[0] == 0x47 &&
                     imageBytes[1] == 0x49 &&
                     imageBytes[2] == 0x46 &&
                     imageBytes[3] == 0x38)
            {
                extension = ".gif";
            }

            string fileName = $"Signature_{Guid.NewGuid():N}{extension}";

            string filePath = Path.Combine(folderPath, fileName);

            File.WriteAllBytes(filePath, imageBytes);

            return filePath;
        }
        public static string CheckSignature(string imagePath)
        {
            if (string.IsNullOrWhiteSpace(imagePath) ||
                !File.Exists(imagePath))
            {
                return "INVALID_IMAGE";
            }

            try
            {
                using Image<Rgba32> image =
                    Image.Load<Rgba32>(imagePath);

                int width = image.Width;
                int height = image.Height;
                int totalPixels = width * height;

                if (width < 50 || height < 30)
                    return "INVALID_SIGNATURE";

                int transparentCount = 0;

                // Find whether the image contains transparency.
                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        if (image[x, y].A < 250)
                            transparentCount++;
                    }
                }

                bool hasTransparency = transparentCount > 0;

                // For opaque images, estimate background
                // from the four corners.
                Rgba32[] corners =
                {
                image[0, 0],
                image[width - 1, 0],
                image[0, height - 1],
                image[width - 1, height - 1]
            };

                int bgR = 0, bgG = 0, bgB = 0;

                foreach (var p in corners)
                {
                    bgR += p.R;
                    bgG += p.G;
                    bgB += p.B;
                }

                bgR /= 4;
                bgG /= 4;
                bgB /= 4;

                int inkPixels = 0;
                int minX = width, minY = height;
                int maxX = -1, maxY = -1;

                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        Rgba32 pixel = image[x, y];
                        bool isInk;

                        if (hasTransparency)
                        {
                            // Transparent background:
                            // visible pixels are potential ink.
                            isInk = pixel.A > 100;
                        }
                        else
                        {
                            // Opaque background:
                            // look for a visible color difference.
                            int difference =
                                Math.Abs(pixel.R - bgR) +
                                Math.Abs(pixel.G - bgG) +
                                Math.Abs(pixel.B - bgB);

                            isInk = difference > 90;
                        }

                        if (isInk)
                        {
                            inkPixels++;
                            minX = Math.Min(minX, x);
                            minY = Math.Min(minY, y);
                            maxX = Math.Max(maxX, x);
                            maxY = Math.Max(maxY, y);
                        }
                    }
                }

                double inkPercentage =
                    (double)inkPixels / totalPixels * 100;

                Console.WriteLine($"Ink Pixels: {inkPixels}");
                Console.WriteLine($"Ink Percentage: {inkPercentage:F3}%");
                Console.WriteLine($"Transparent: {hasTransparency}");

                if (inkPixels < 50 || inkPercentage < 0.1)
                    return "INVALID_SIGNATURE";

                int signWidth = maxX - minX + 1;
                int signHeight = maxY - minY + 1;

                if (signWidth < width * 0.08 ||
                    signHeight < height * 0.02)
                {
                    return "INVALID_SIGNATURE";
                }

                return "ISVALID_SIGNED";
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return "INVALID_IMAGE";
            }
        }
    }
        //public class SignatureValidator
        //{
        //    public static string CheckSignature(string imagePath)
        //    {
        //        using Mat original = Cv2.ImRead(imagePath, ImreadModes.Grayscale);

        //        if (original.Empty())
        //            return "INVALID_IMAGE";

        //        // Remove outer margins and possible screenshot borders.
        //        int margin = Math.Min(5, Math.Min(original.Width, original.Height) / 10);

        //        if (original.Width <= margin * 2 || original.Height <= margin * 2)
        //            return "INVALID_IMAGE";

        //        using Mat cropped = new Mat(original, new Rect(margin, margin, original.Width - margin * 2, original.Height - margin * 2));

        //        using Mat binary = new Mat();

        //        // Convert dark handwriting to white foreground.
        //        Cv2.Threshold(cropped, binary, 0, 255, ThresholdTypes.BinaryInv | ThresholdTypes.Otsu);

        //        // Detect how much ink is present.
        //        int inkPixels = Cv2.CountNonZero(binary);

        //        double inkRatio = (double)inkPixels /
        //            (binary.Rows * binary.Cols);

        //        if (inkPixels < 20 || inkRatio < 0.0005)
        //            return "BLANK_OR_NO_INK";

        //        if (inkRatio > 0.40)
        //            return "UNCERTAIN";

        //        // Find connected handwriting components.
        //        using Mat labels = new Mat();
        //        using Mat stats = new Mat();
        //        using Mat centroids = new Mat();

        //        int componentCount = Cv2.ConnectedComponentsWithStats(binary, labels, stats, centroids, PixelConnectivity.Connectivity8, MatType.CV_32S);

        //        int significantComponents = 0;

        //        for (int i = 1; i < componentCount; i++)
        //        {
        //            int area = stats.At<int>(i, (int)ConnectedComponentsTypes.Area);

        //            if (area >= 10)
        //                significantComponents++;
        //        }

        //        Console.WriteLine($"Ink Ratio: {inkRatio:P2}");
        //        Console.WriteLine($"Components: {significantComponents}");

        //        // Heuristic detection, not proof of a signature.
        //        if (significantComponents >= 2 && inkRatio < 0.20)
        //        {
        //            //"SIGNATURE_CANDIDATE";
        //            return "ISVALID_SIGNED";
        //        }

        //        return "UNCERTAIN";
        //    }

        //    public static string SaveImage(byte[] imageBytes)
        //    {
        //        if (imageBytes == null || imageBytes.Length == 0)
        //            throw new ArgumentException("Image byte array is empty.");

        //        string folderPath = @"C:\Temp\NEMSIS_Images";

        //        Directory.CreateDirectory(folderPath);

        //        // Detect image format from the bytes
        //        string extension = ".bin";

        //        if (imageBytes.Length >= 8 &&
        //            imageBytes[0] == 0x89 &&
        //            imageBytes[1] == 0x50 &&
        //            imageBytes[2] == 0x4E &&
        //            imageBytes[3] == 0x47)
        //        {
        //            extension = ".png";
        //        }
        //        else if (imageBytes.Length >= 3 &&
        //                 imageBytes[0] == 0xFF &&
        //                 imageBytes[1] == 0xD8 &&
        //                 imageBytes[2] == 0xFF)
        //        {
        //            extension = ".jpg";
        //        }
        //        else if (imageBytes.Length >= 4 &&
        //                 imageBytes[0] == 0x47 &&
        //                 imageBytes[1] == 0x49 &&
        //                 imageBytes[2] == 0x46 &&
        //                 imageBytes[3] == 0x38)
        //        {
        //            extension = ".gif";
        //        }

        //        string fileName = $"Signature_{Guid.NewGuid():N}{extension}";

        //        string filePath = Path.Combine(folderPath, fileName);

        //        File.WriteAllBytes(filePath, imageBytes);

        //        return filePath;
        //    }
        //}

    }
