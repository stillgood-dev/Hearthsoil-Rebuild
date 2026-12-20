using UnityEngine;

[CreateAssetMenu(fileName = "NewResource", menuName = "Hearthsoil/Resource")]
public class ResourceData : ScriptableObject
{
    // eventually move the parameters in ReceivableObjectController entirely to here
    [Header("Resource")]
    public ResourceType resourceType;
    public string resourceName;
    public string resourceNamePlural;
    public Sprite inventorySprite;

    [Header("Consumption")]
    public bool isEdible;
    public float satietyRestoration;
    public float energyRestoration;

    [Header("Storage")]
    public bool isStorable = true;
    public bool canStoreInBasket = false;
}
