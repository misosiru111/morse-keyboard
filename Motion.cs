using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace MorseKeyboard;

/// <summary>
/// The one animation in the overlay: a finished letter's light dying away. With Windows' animation
/// effects turned off it stays lit for the same time and then goes out, so the feedback is kept.
/// </summary>
internal static class Motion
{
    private static readonly TimeSpan FlashTime = TimeSpan.FromMilliseconds(750);

    public static AnimationTimeline FadeOut() => SystemParameters.ClientAreaAnimation
        ? new DoubleAnimation(1, 0, FlashTime)
        {
            FillBehavior = FillBehavior.Stop,
            EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseIn },
        }
        : new DoubleAnimationUsingKeyFrames
        {
            FillBehavior = FillBehavior.Stop,
            KeyFrames = { new DiscreteDoubleKeyFrame(1, TimeSpan.Zero), new DiscreteDoubleKeyFrame(0, FlashTime) },
        };

    public static AnimationTimeline Cool(Color from, Color to) => SystemParameters.ClientAreaAnimation
        ? new ColorAnimation(from, to, FlashTime) { FillBehavior = FillBehavior.Stop }
        : new ColorAnimationUsingKeyFrames
        {
            FillBehavior = FillBehavior.Stop,
            KeyFrames = { new DiscreteColorKeyFrame(from, TimeSpan.Zero), new DiscreteColorKeyFrame(to, FlashTime) },
        };
}
