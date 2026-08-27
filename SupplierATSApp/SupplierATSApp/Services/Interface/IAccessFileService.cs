using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplierATSApp.Service.Interface
{
    public interface IAccessFileService
    {
        void CreateFile(string filePath, Object obj, string fileName);
        string WriteLog();
        string LocalPath();
        void DeleteExistingAPKFile();
        ImageSource RetriveFile(string filepath);
        byte[] RetriveFileAsBytes(string filepath);
        bool HandleLogFile();
    }
}
