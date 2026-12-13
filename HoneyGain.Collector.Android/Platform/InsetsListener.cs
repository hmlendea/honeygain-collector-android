using System;

using Android.Views;

using AndroidX.Core.Graphics;
using AndroidX.Core.View;

using JavaObject = Java.Lang.Object;

namespace HoneyGain.Collector.Android.Platform
{
    internal sealed class InsetsListener(
        View root,
        int initialLeft,
        int initialTop,
        int initialRight,
        int initialBottom) : JavaObject, IOnApplyWindowInsetsListener
    {
        private readonly View root = root;
        private readonly int initialLeft = initialLeft;
        private readonly int initialTop = initialTop;
        private readonly int initialRight = initialRight;
        private readonly int initialBottom = initialBottom;

        /// <summary>
        /// Applies the system bar and keyboard insets to the padded content.
        /// </summary>
        /// <param name="view">The view that received the insets.</param>
        /// <param name="insets">The insets that the platform reported.</param>
        /// <returns>The insets, unchanged.</returns>
        public WindowInsetsCompat OnApplyWindowInsets(View? view, WindowInsetsCompat? insets)
        {
            if (insets is null)
            {
                return null!;
            }

            Insets systemBars = insets.GetInsets(
                WindowInsetsCompat.Type.SystemBars() | WindowInsetsCompat.Type.DisplayCutout());
            int keyboardBottom = insets.GetInsets(WindowInsetsCompat.Type.Ime()).Bottom;

            root.SetPadding(
                initialLeft + systemBars.Left,
                initialTop + systemBars.Top,
                initialRight + systemBars.Right,
                initialBottom + Math.Max(systemBars.Bottom, keyboardBottom));

            return insets;
        }
    }
}
