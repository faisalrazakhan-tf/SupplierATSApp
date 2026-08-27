using Acr.UserDialogs;
using CommunityToolkit.Maui;
using Microsoft.Maui.Handlers;
using SupplierATSApp.Helpers;

namespace SupplierATSApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiCommunityToolkit()
            .UsePrismApp<App>(PrismStartup.Configure)
            .ConfigureMauiHandlers(handlers =>
            {
                handlers.AddHandler<NoUnderlineEntry, EntryHandler>();
                handlers.AddHandler<NoUnderlineDatePicker, DatePickerHandler>();
                handlers.AddHandler<NoUnderLinePicker, PickerHandler>();
            })
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

#if ANDROID

        EntryHandler.Mapper.AppendToMapping("NoUnderline", (handler, view) =>
        {
            handler.PlatformView.BackgroundTintList =
                Android.Content.Res.ColorStateList.ValueOf(
                    Android.Graphics.Color.Transparent);

            if (view is NoUnderlineEntry)
                return;

            handler.PlatformView.ShowSoftInputOnFocus = false;
        });

        DatePickerHandler.Mapper.AppendToMapping("NoUnderline", (handler, view) =>
        {
            handler.PlatformView.BackgroundTintList =
                Android.Content.Res.ColorStateList.ValueOf(
                    Android.Graphics.Color.Transparent);

            if (view is NoUnderlineDatePicker)
                return;

            handler.PlatformView.ShowSoftInputOnFocus = false;
        });

        PickerHandler.Mapper.AppendToMapping("NoUnderline", (handler, view) =>
        {
            handler.PlatformView.BackgroundTintList =
                Android.Content.Res.ColorStateList.ValueOf(
                    Android.Graphics.Color.Transparent);

            if (view is NoUnderLinePicker)
                return;

            handler.PlatformView.ShowSoftInputOnFocus = false;
        });

        UserDialogs.Init(() => Platform.CurrentActivity);

#endif

        return builder.Build();
    }
}
