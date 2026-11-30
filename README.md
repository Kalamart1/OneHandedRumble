# OneHandedRumble

RUMBLE mod that adds an accessibility option for one-handed players.

## How to install the mod
1. Install MelonLoader
2. Run Game
3. Drop Folders into Rumble Folder
4. Play Game

## How it works
When playing in one-handed mode, one of the controllers isn't tracked at all, and the corresponding hand mirrors the real one instead. At any point, you can press the trigger on either controller to stop the mirroring, and the simulated hand will be frozen in place. You can use this to do all asymmetrical moves such as straight or disc (any move at all, really), by first reaching one hand position, pressing the trigger, then reaching the second hand position. Sprinting is also possible with the right trigger timing.

## Help, I can't get through the T-pose loader scene!
By default, installing the mod does not change the game at all, it starts in normal two-handed mode. You need to change the options to disable one of the hands. UI Framework can be opened even in the loader scene by pressing F9. Navigate to the "OneHandedRumble" tab, and change the tracking mode.

## T-pose measurement
The two measurement buttons are replaced by only one of the two when the game runs in one-handed mode (the instruction statues are updated accordingly). This works both in the gym and in the loader scene.

## Configuration options
- **Tracking mode**: choose between tracking both hands (normal), only the left hand, only the right hand, or none of the hands (weird choice but you do you).
- **Primary button function**: choose whether the active controller's primary button activates mute or push-to-talk (default is push-to-talk)
- **Joystick function**: choose whether the active controller's joystick controls walking or turning  (default is walk)
- **Keep haptics**: if true, the haptic signals will be kept active on the disabled controller (no haptics by default).

Notice that the second controller is never *completely* disabled. It is possible to play without a second controller at all of course (you can even remove the batteries if you wish), but it can be nice to still have it for secondary actions such as mute and turn. This is intended for users whose disabled hand can hold the controller despite not being able to perform poses.

## It doesn't work in matches?
The mod automatically switches to normal two-handed mode when starting a match. Matches in RUMBLE give you two currencies, battle points and gear coins, are these off-limits for gameplay-altering mods. This rule ensures a fair multiplayer experience for all. An improver version that can run in no-rewards matches is in the works.

You can still enjoy the mod in your gym and in parks however! So you can still have one-handed matches, but without rank progression.

## Help And Other Resources
Get help and find other resources in the Modding Discord:
https://discord.gg/fsbcnZgzfa
