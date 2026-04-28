using Android.Runtime;
using Avalonia;
using Avalonia.Android;
using System;
using System.Collections.Generic;
using System.Text;

namespace Player.Avalonia.Android
{
    internal class MainApplication: AvaloniaAndroidApplication<App>
    {
        public MainApplication(IntPtr handle, JniHandleOwnership ownership)
            : base(handle, ownership)
        {
        }

        protected override AppBuilder CustomizeAppBuilder(AppBuilder builder)
        {
            return base.CustomizeAppBuilder(builder)
                .WithInterFont();
        }
    }
}
