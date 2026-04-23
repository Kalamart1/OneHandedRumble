using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using MelonLoader;
using OneHandedRumble; // The namespace of your mod class
// ...
[assembly: MelonInfo(typeof(OneHandedRumble.MyMod), OneHandedRumble.BuildInfo.ModName, OneHandedRumble.BuildInfo.ModVersion, OneHandedRumble.BuildInfo.Author)]
[assembly: VerifyLoaderVersion(0, 6, 5, true)]
[assembly: MelonGame("Buckethead Entertainment", "RUMBLE")]
[assembly: MelonColor(255, 255, 31, 90)]
[assembly: MelonAuthorColor(255, 255, 31, 90)]
[assembly: MelonAdditionalDependencies("UIFramework", "RumbleModdingAPI")]

// General Information about an assembly is controlled through the following
// set of attributes. Change these attribute values to modify the information
// associated with an assembly.
[assembly: AssemblyDescription(OneHandedRumble.BuildInfo.Description)]
[assembly: AssemblyCopyright("Copyright ©  2024")]
[assembly: AssemblyTrademark("")]
[assembly: AssemblyCulture("")]

// Setting ComVisible to false makes the types in this assembly not visible
// to COM components.  If you need to access a type in this assembly from
// COM, set the ComVisible attribute to true on that type.
[assembly: ComVisible(false)]

// The following GUID is for the ID of the typelib if this project is exposed to COM
[assembly: Guid("621d30a5-8fa1-4d87-9826-92c0149b033e")]
