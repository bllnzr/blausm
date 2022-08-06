#import <Foundation/Foundation.h>
#import "AVFoundation/AVFoundation.h"
 
@interface JBiOSNative : NSObject
+(void)updateAudioSessionImplementation;
@end
 
@implementation JBiOSNative
 
+ (void) updateAudioSessionImplementation {
	NSLog(@"Updating audio session");

    AVAudioSession *audioSession = [AVAudioSession sharedInstance];
    [audioSession setCategory:AVAudioSessionCategoryPlayback error:nil];
    [audioSession setActive:YES error:nil];
}
 
@end

extern "C" void _JBIOSNative_UpdateAudioSession() {
    [JBiOSNative updateAudioSessionImplementation];
}
