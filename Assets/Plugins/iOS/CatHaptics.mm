// iOS vibrations for HapticPlayer (CatConveyor.Game). Unity includes this file only in iOS builds.
// kind is CatConveyor.Core.Haptic: 1 light, 2 medium, 3 heavy (taps), 4 success (the win pattern),
// 5 nope (a refused tap, the system warning), 6 burst (a big combo), 7 beat (a full belt's heartbeat).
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
    else if (kind == 4 || kind == 5)
    {
        if (notifications == nil) notifications = [[UINotificationFeedbackGenerator alloc] init];
        [notifications notificationOccurred:kind == 4 ? UINotificationFeedbackTypeSuccess : UINotificationFeedbackTypeWarning];
        [notifications prepare];
    }
    else if (kind == 6 || kind == 7)
    {
        // Two hits: a burst is heavy then heavier, a heartbeat a light lub and a softer dub.
        UIImpactFeedbackGenerator *generator = Impact(kind == 6 ? 2 : 0);
        [generator impactOccurredWithIntensity:kind == 6 ? .8 : 1];
        dispatch_after(dispatch_time(DISPATCH_TIME_NOW, (int64_t)((kind == 6 ? .08 : .1) * NSEC_PER_SEC)), dispatch_get_main_queue(), ^{
            [generator impactOccurredWithIntensity:kind == 6 ? 1 : .5];
            [generator prepare];
        });
    }
}
