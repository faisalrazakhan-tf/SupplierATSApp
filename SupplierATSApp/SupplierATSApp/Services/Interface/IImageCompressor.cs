using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplierATSApp.Services.Interface
{
    public interface IImageCompressor
    {
        byte[] CompressImage(byte[] imageData, int quality);
    }
}
