#import "UnityAppController.h"
#import "AVFoundation/AVFoundation.h"
 
@interface JBAppController: UnityAppController {}
 
-(void)setAudioSession;
 
@end
 
@implementation JBAppController
 
-(void) startUnity: (UIApplication*) application {
    [super startUnity: application];  //call the super.
    [self setAudioSession];
}
 
- (void)setAudioSession {
    AVAudioSession *audioSession = [AVAudioSession sharedInstance];
    [audioSession setCategory:AVAudioSessionCategoryPlayback error:nil];
    [audioSession setActive:YES error:nil];
}
 
@end
 
IMPL_APP_CONTROLLER_SUBCLASS(JBAppController)
