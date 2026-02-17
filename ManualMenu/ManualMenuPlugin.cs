using BepInEx;
using Silksong.ModMenu.Elements;
using Silksong.ModMenu.Models;
using Silksong.ModMenu.Plugin;
using Silksong.ModMenu.Screens;
using System;
using System.Linq;
using TeamCherry.Localization;

namespace ManualMenu;

[BepInAutoPlugin(id: "io.github.kaycodes13.manualmenu")]
[BepInDependency("org.silksong-modding.modmenu", "0.4.1")]
[BepInDependency("org.silksong-modding.i18n", "0.1.0")]
public partial class ManualMenuPlugin : BaseUnityPlugin, IModMenuCustomMenu {

	private void Awake() {
		Logger.LogInfo($"Plugin {Name} ({Id}) has loaded!");
	}

	internal enum TestEnum {
		ValueOne,
		ValueTwo,
		ValueThree
	}

	public static LocalisedString GetLocalised(string key) => new($"Mods.{Id}", key);

	public string ModMenuName() => $"{Name}!!!";

	public AbstractMenuScreen BuildCustomMenu() {
		TextButton button = new(GetLocalised("BUTTON"));

		ChoiceElement<bool> boolElt = new(GetLocalised("BOOL_LABEL"), ChoiceModels.ForBool());

		ListChoiceModel<TestEnum> enumModel = new([.. Enum.GetValues(typeof(TestEnum)).Cast<TestEnum>()]) {
			DisplayFn = (_, value) => GetLocalised($"ENUM_{Enum.GetName(typeof(TestEnum), value)}")
		};
		ChoiceElement<TestEnum> enumElt = new(GetLocalised("ENUM_LABEL"), enumModel);

		SimpleMenuScreen screen = new(ModMenuName());
		screen.AddRange([button, boolElt, enumElt]);
		return screen;
	}
}