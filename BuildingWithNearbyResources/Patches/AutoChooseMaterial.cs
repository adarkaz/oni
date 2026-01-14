using HarmonyLib;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
// 💤
namespace BuildingWithNearbyResources.Patches;

// MaterialSelector::RefreshToggleContents
/* add func 

					value.onClick += delegate()
					{
                    here
						this.OnSelectMaterial(elem, this.activeRecipe, false);
					};
*/

[HarmonyPatch]
public static class IgnoreSelectorIfItWasClicked
{
    static MethodBase TargetMethod()
    {
        var displayClass = AccessTools.Inner(
            typeof(MaterialSelector),
            "<>c__DisplayClass30_0"
        );

        return AccessTools.Method(
            displayClass,
            "<RefreshToggleContents>b__1"
        );
    }
    static void Prefix(object __instance)
    {
        // __instance IS <>c__DisplayClass30_0

        var selector = (MaterialSelector)
            AccessTools.Field(__instance.GetType(), "<>4__this")
                .GetValue(__instance);

        AutoChooseMaterial.IgnoreThis.Add(selector);
    }
}

//  MaterialSelector AutoSelectAvailableMaterial
// main cycle of choosing most optimal resourse to build
[HarmonyPatch(typeof(ProductInfoScreen), nameof(ProductInfoScreen.Update))]
public static class AutoChooseMaterial
{
    public static List<MaterialSelector> IgnoreThis = new();
    public static void Postfix(ProductInfoScreen __instance)
    {
        // if visualise build is null (preview build)
        if (BuildTool.Instance?.visualizer == null) return;

        // material selector 
        // if build consists of two varinats of materials like fiber and metal 
        foreach (MaterialSelector materialSelector in __instance.materialSelectionPanel.materialSelectors)
        {
            //Recipe.Ingredient activeIngridient = activeIngridientField.GetValue(materialSelector) as Recipe.Ingredient;
            //materialSelector.LayoutContainer.activeSelf

            // ingrideent choosen by player, context menu with exact ingrident is opened
            //if (materialSelector.LayoutContainer.activeSelf) continue;

            // if player choose any material in this selector he will be ignored
            if (IgnoreThis.Contains(materialSelector)) continue;

            // all current element buttons 
            var avalibleResourses = materialSelector.ElementToggles
                .Where(x => IsAvalibleToUse(materialSelector, x))
                .ToList();

            if (avalibleResourses.Count <= 1) continue;

            var optimal = Utils.FindOptimalResourceTag(
                BuildTool.Instance.visualizer.transform.position,
                avalibleResourses.Select(x => x.Key).ToList(),
                materialSelector.activeMass);

            if (optimal == Tag.Invalid) continue;

            if (materialSelector.CurrentSelectedElement == optimal) continue;

            materialSelector.OnSelectMaterial(optimal, materialSelector.activeRecipe);
        }
    }

    // default oni check 
    public static bool IsAvalibleToUse(MaterialSelector selector, KeyValuePair<Tag, KToggle> element)
    {
        return DiscoveredResources.Instance.IsDiscovered(element.Key) && selector.IsEnoughMass(element.Key) || DebugHandler.InstantBuildMode || Game.Instance.SandboxModeActive;
    }
}

//  MaterialSelector AutoSelectAvailableMaterial
// when build menu is closed this called, clearing all temp 
[HarmonyPatch(typeof(MaterialSelector), nameof(MaterialSelector.ClearMaterialToggles))]
public static class ClearIgnoredListWhenMenuClosed
{
    public static void Prefix(MaterialSelector __instance)
    {
        AutoChooseMaterial.IgnoreThis.Clear();
    }
}
