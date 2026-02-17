using BepInEx;
using Silksong.ModMenu.Models;

namespace AutoMenu;

[BepInAutoPlugin(id: "io.github.kaycodes13.automenu")]
[BepInDependency("org.silksong-modding.modmenu", "0.4.1")]
public partial class AutoMenuPlugin : BaseUnityPlugin {
	private void Awake() {
		Config.Bind("General", "Option1", true);
		Config.Bind("General", "Option2", NamelessEnum.ValueOne);
		Config.Bind("General", "Option3", NamedEnum.ValueOne);

		Logger.LogInfo($"Plugin {Name} ({Id}) has loaded!");
	}
}
public enum NamelessEnum {
	ValueOne,
	ValueTwo,
	ValueThree
}

public enum NamedEnum {
	[ModMenuName("First value")]
	ValueOne,

	[ModMenuName("Second value")]
	ValueTwo,

	[ModMenuName("Third value")]
	ValueThree
}
