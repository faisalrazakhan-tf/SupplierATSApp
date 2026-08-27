using Android.Graphics;
using SupplierATSApp.Services.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplierATSApp.Platforms.Android
{
    public class ImageCompressor : IImageCompressor
    {
        public byte[] CompressImage(byte[] imageData, int quality)
        {
            Bitmap bitmap = BitmapFactory.DecodeByteArray(imageData, 0, imageData.Length);
            using (var stream = new MemoryStream())
            {
                bitmap.Compress(Bitmap.CompressFormat.Jpeg, quality, stream);
                return stream.ToArray();
            }
        }
    }
}
