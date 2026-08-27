using Android.Content;
using Android.OS;
using Android.Provider;
using SupplierATSApp.Service.Interface;
using Application = Android.App.Application;
using Uri = Android.Net.Uri;
using FileProvider = AndroidX.Core.Content.FileProvider;

[assembly: Dependency(typeof(SupplierATSApp.Platforms.Android.PackageManagerService))]
namespace SupplierATSApp.Platforms.Android
{
    public class PackageManagerService : IPackageManagerService
    {
        public bool CanRequestPackageInstalls()
        {
            if (Build.VERSION.SdkInt >= BuildVersionCodes.O)
            {
                var context = Application.Context;
                return context.PackageManager.CanRequestPackageInstalls();
            }

            return true;
        }

        public void OpenUnknownSourcesSettings()
        {
            var context = Application.Context;
            Intent intent;

            if (Build.VERSION.SdkInt >= BuildVersionCodes.O)
            {
                intent = new Intent(Settings.ActionManageUnknownAppSources);
                string packageName = context.PackageName;
                intent.SetData(Uri.Parse("package:" + packageName));
            }
            else
            {
                intent = new Intent(Settings.ActionSecuritySettings);
            }

            intent.SetFlags(ActivityFlags.NewTask);
            context.StartActivity(intent);
        }

        public void InstallApk(string apkPath)
        {
            var context = Application.Context; // Explicit namespace
            var apkFile = new Java.IO.File(apkPath);

            if (!apkFile.Exists())
            {
                throw new FileNotFoundException("APK file not found at the specified path.", apkPath);
            }
            var apkUri = FileProvider.GetUriForFile(context,$"{context.PackageName}.fileprovider",apkFile);
            var intent = new Intent(Intent.ActionView);
            intent.SetDataAndType(apkUri, "application/vnd.android.package-archive");
            intent.SetFlags(ActivityFlags.NewTask | ActivityFlags.GrantReadUriPermission);
            context.StartActivity(intent);
        }
    }
}
