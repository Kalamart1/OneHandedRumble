using System.ComponentModel.DataAnnotations;
using System.IO;
using MelonLoader;
using OneHandedRumble;
using UIFramework;

namespace OneHandedRumble
{
	/** 
	 * <summary>
	 * Class responsible for Defining MelonPreferences
	 * </summary>
	 */
	internal class Preferences
	{
		internal static MelonPreferences_Category InputCategory;

        internal static MelonPreferences_Entry<Modes> Mode;
        internal static MelonPreferences_Entry<PrimaryButtonFunctions> PrimaryButtonFunction;
        internal static MelonPreferences_Entry<JoystickFunctions> JoystickFunction;
        internal static MelonPreferences_Entry<bool> KeepHaptics;

        /**
		 * <summary>
		 * Initializes the MelonPreferences entries and creates the config file if it doesn't exist.
		 * </summary>
		 */
        internal static void PrefInit()
		{
			if (!Directory.Exists(MyMod.USER_DATA))
				Directory.CreateDirectory(MyMod.USER_DATA);


			InputCategory = MelonPreferences.CreateCategory("Input", "Input Settings");
			InputCategory.SetFilePath(Path.Combine(MyMod.USER_DATA, MyMod.CONFIG_FILE));

            Mode = InputCategory.CreateEntry("Mode", Modes.Both, "Tracking mode",
                "Choose which controllers should be tracked.");
            PrimaryButtonFunction = InputCategory.CreateEntry("PrimaryButtonFunction", PrimaryButtonFunctions.PushToTalk, "Primary Button Function",
                "In one-handed mode only: choose the action that will be tied to the primary button on the enabled controller." +
				"The other action is still available on the disabled controller.");
            JoystickFunction = InputCategory.CreateEntry("JoystickFunction", JoystickFunctions.Walk, "Joystick Function",
                "In one-handed mode only: choose the action that will be tied to the joystick on the enabled controller." +
                "The other action is still available on the disabled controller.");
            KeepHaptics = InputCategory.CreateEntry("KeepHaptics", false, "Keep Haptics",
                "Set to true if you keep the disabled controller in hand and want it to get all haptic signals.");
        }
    }

    /**
	 * <summary>
	 * Enum defining the possible actions for the primary button on the enabled controller
	 * </summary>
	 */
    internal enum Modes
    {
        [Display(Name = "Both hands (normal)")]
        Both,
        [Display(Name = "Left hand only")]
        Left,
        [Display(Name = "Right hand only")]
        Right,
        [Display(Name = "No hands (...why?)")]
        None
    }

    /**
	 * <summary>
	 * Enum defining the possible actions for the primary button on the enabled controller
	 * </summary>
	 */
    internal enum PrimaryButtonFunctions
	{
        [Display(Name = "Push-To-Talk")]
        PushToTalk,
        Mute
    }

    /**
	 * <summary>
	 * Enum defining the possible actions for the joystick on the enabled controller
	 * </summary>
	 */
    internal enum JoystickFunctions
    {
        Walk,
        Turn
    }
}