using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    [Header("Resources")]
    [SerializeField] private List<InventoryResource> resources = new();

    [Header("Tools")]
    [SerializeField] private List<EquippedTool> tools = new();

    [Header("Parameter")]
    [SerializeField] private int maxQuantity = 20;

    [Header("Debug")]
    [SerializeField] private bool testTool = false;
    [SerializeField] private EquippedTool testToolType = EquippedTool.None;

    public List<InventoryResource> Resources => resources;

    private void Start()
    {
        if (testTool)
        {
            AddTool(testToolType);
        }
    }

    public int GetAvailableSpace(ResourceType resourceType)
    {
        foreach (InventoryResource resource in resources)
        {
            if(resource.resourceType == resourceType)
            {
                return Mathf.Max(0, maxQuantity - resource.quantity);
            }
        }
        return 0;
    }

    // add tool to player inventory
    public void AddTool(EquippedTool tool)
    {
        if (tool == EquippedTool.None) return;
        // don't add if we've already got it
        if(tools.Contains(tool)) return;

        tools.Add(tool);   
    }

    // check whether a player owns a tool
    public bool HasTool(EquippedTool tool)
    {
        return tools.Contains(tool);
    }

    public bool HasDiscovered(ResourceType resourceType)
    {
        foreach(InventoryResource resource in resources)
        {
            if(resource.resourceType == resourceType)
            {
                return resource.discovered;
            }
        }

        return false;
    }

    public void DiscoverResource(ResourceType resourceType)
    {
        foreach(InventoryResource resource in resources)
        {
            if(resource.resourceType == resourceType)
            {
                resource.discovered = true;
                return;
            }
        }
    }

    public int AddResource(ResourceType resourceType, int amount = 1)
    {
        if (amount <= 0) return 0;

        foreach (InventoryResource resource in resources)
        {
            if(resource.resourceType == resourceType)
            {
                int availableSpace = Mathf.Max(0, maxQuantity - resource.quantity);
                int amountToStore = Mathf.Min(amount, availableSpace);

                resource.quantity += amountToStore;

                return amountToStore;
            }
        }
        return 0;
    }


    public void DepleteResource(ResourceType resourceType, int amount = 1)
    {
        foreach(InventoryResource resource in resources)
        {
            if(resource.resourceType == resourceType)
            {
                resource.quantity = Mathf.Max(0, resource.quantity - amount);
                return;
            }
        }
    }
}
