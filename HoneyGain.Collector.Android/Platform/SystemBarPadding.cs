using System;

using Android.App;
using Android.Views;

using AndroidX.Core.View;

namespace HoneyGain.Collector.Android.Platform
{
    /// <summary>
    /// Keeps the content of a screen clear of the system bars and of the keyboard.
    /// </summary>
    public static class SystemBarPadding
    {
        /// <summary>
        /// Draws the window edge to edge so that the insets of the system bars are reported to the content.
        /// </summary>
        /// <param name="activity">The activity whose window is adjusted.</param>
        public static void EnableEdgeToEdge(Activity activity)
        {
            ArgumentNullException.ThrowIfNull(activity);

            WindowCompat.SetDecorFitsSystemWindows(activity.Window!, false);
        }

        /// <summary>
        /// Pads a view by the system bars and by the keyboard, on top of its own padding.
        /// </summary>
        /// <param name="root">The content root of the screen.</param>
        public static void ApplyTo(View root)
        {
            ArgumentNullException.ThrowIfNull(root);

            int initialLeft = root.PaddingLeft;
            int initialTop = root.PaddingTop;
            int initialRight = root.PaddingRight;
            int initialBottom = root.PaddingBottom;

            ViewCompat.SetOnApplyWindowInsetsListener(
                root,
                new InsetsListener(root, initialLeft, initialTop, initialRight, initialBottom));

            ViewCompat.RequestApplyInsets(root);
        }
    }
}
