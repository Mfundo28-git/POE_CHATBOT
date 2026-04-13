using System;
using System.Drawing;


namespace POE_CHATBOT
{
    public class logo
    {
        //get the path of where the project is amd logo

        string path_logo = AppDomain.CurrentDomain.BaseDirectory;



        public logo()
        {
            // calling scii
            sci();
        }

        private void sci()
        {

            //REPLACE BIN AND DEBUG ->BIN\DEBUG

            string full_path = path_logo.Replace(@"\bin\Debug\", @"\logo.jpeg");

            //path of the logo [ where the logo is ]
            string path = full_path;

            Bitmap image = new Bitmap(path);

            // Resize for better console fit
            int width = 150;
            int height = 70; //(image.Height * width) / image.Width;
            Bitmap resized = new Bitmap(image, new Size(width, height));

            // Default color , you can set yours before this line
            string asciiChars = "@#S%?*+;:,. ";

            //start by the height
            for (int y = 0; y < resized.Height; y++)
            {
                //then width
                for (int x = 0; x < resized.Width; x++)
                {
                    //color the pixel on x and y
                    Color pixel = resized.GetPixel(x, y);

                    // Convert to grayscale
                    int gray = (pixel.R + pixel.G + pixel.B) / 3;

                    // Map grayscale to ASCII
                    int index = (gray * (asciiChars.Length - 1)) / 255;

                    Console.Write(asciiChars[index] );
                }
                Console.WriteLine();
            }
        }//end sci




    
    }//end class
}//end namespace