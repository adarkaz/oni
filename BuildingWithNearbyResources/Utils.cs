using System.Collections.Generic;
using UnityEngine;

namespace BuildingWithNearbyResources.Patches;

public static class Utils
{
    public static Tag FindOptimalResourceTag(Vector2 myPosition, List<Tag> availableTags, float requiredMass)
    {
        if (availableTags == null || availableTags.Count == 0)
            return Tag.Invalid;

        Tag bestTag = Tag.Invalid;
        float bestScore = float.MaxValue;

        foreach (var tag in availableTags)
        {
            if (!ClusterManager.Instance.activeWorld.worldInventory.Inventory
                .TryGetValue(tag, out var pickupables) || pickupables.Count == 0)
                continue;

            var itemsInfo = new List<(Pickupable pickupable, float distance, float mass)>();
            float totalAvailableMass = 0f;

            foreach (var pickupable in pickupables)
            {
                if (pickupable == null) continue;

                if (pickupable.TryGetComponent(out PrimaryElement primaryElement))
                {
                    float mass = primaryElement.Mass;
                    float distance = Vector2.Distance(myPosition, pickupable.transform.position);

                    itemsInfo.Add((pickupable, distance, mass));
                    totalAvailableMass += mass;
                }
            }

            if (totalAvailableMass < requiredMass)
                continue;

            itemsInfo.Sort((a, b) => a.distance.CompareTo(b.distance));

            float accumulatedMass = 0f;
            float totalDistance = 0f;
            int itemsCount = 0;

            foreach (var item in itemsInfo)
            {
                accumulatedMass += item.mass;
                totalDistance += item.distance;
                itemsCount++;

                if (accumulatedMass >= requiredMass)
                    break;
            }

            float averageDistance = totalDistance / itemsCount;
            float score = averageDistance * (1 + (itemsCount * 0.1f));

            if (score < bestScore)
            {
                bestScore = score;
                bestTag = tag;
            }
        }

        return bestTag;
    }
}

// Ingredient\

// ok so what to do 
// update all ingrideents while player is hovering his mouse (js patch the method when game update it)
// there is event OnRecipeElementsFullySelected
// patch ProductInfoScreen onElementsFullySelected.Signal in order to not issue this event when player not selected it 

// MaterialSelectionPanelL::AllSelectorsSelected

// grab each material selector and check if value for is WAS setted 
// do not change it when it is 

// func which is one time refreshing all 
// MaterialSelector::RefreshToggleContents

// list where all recipes and resourses for it stored -> MaterialSelector::ElementToggles

// there is where material is selected IS VERY GOOD METHOD
// MaterialSelector::OnSelectMaterial

// MaterialSelector::MaterialSelector selecting for last one or for most massed material in world


// strange method which is 
// ProductInfoScreen::Update 
// causes this.materialSelectionPanel.AutoSelectAvailableMaterial();
// idk if this loop

// MaterialSelectionPanel AutoSelectAvailableMaterial

// i will try patch ProductInfoScreen::Update in case it run every time and that func is just denying?