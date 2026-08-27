using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplierATSApp.Service.Interface
{
    public interface IPackageManagerService
    {
        bool CanRequestPackageInstalls();
        void OpenUnknownSourcesSettings();
        void InstallApk(string apkPath);
    }

}
