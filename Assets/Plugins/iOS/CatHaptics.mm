// iOS vibrations for HapticPlayer (CatConveyor.Game). Unity includes this file only in iOS builds.
// kind is CatConveyor.Core.Haptic: 1 light, 2 medium, 3 heavy (taps), 4 success (the win pattern).
// The generators are kept and prepared again after each use, so the next tap starts without delay.
// iPhones without a Taptic Engine (6s and older) simply do not vibrate.
#import <UIKit/UIKit.h>

static UIImpactFeedbackGenerator *impacts[3];
static UINotificationFeedbackGenerator *notifications;

static UIImpactFeedbackGenerator *Impact(int index)
{
    static const UIImpactFeedbackStyle styles[3] = { UIImpactFeedbackStyleLight, UIImpactFeedbackStyleMedium, UIImpactFeedbackStyleHeavy };
    if (impacts[index] == nil) impacts[index] = [[UIImpactFeedbackGenerator alloc] initWithStyle:styles[index]];
    return impacts[index];
}

extern "C" void CatHaptics_Play(int kind)
{
    if (kind >= 1 && kind <= 3)
    {
        UIImpactFeedbackGenerator *generator = Impact(kind - 1);
        [generator impactOccurred];
        [generator prepare];
    }
    else if (kind == 4)
    {
        if (notifications == nil) notifications = [[UINotificationFeedbackGenerator alloc] init];
        [notifications notificationOccurred:UINotificationFeedbackTypeSuccess];
        [notifications prepare];
    }
}
