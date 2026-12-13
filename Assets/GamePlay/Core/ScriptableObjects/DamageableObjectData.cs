using UnityEngine;

[CreateAssetMenu(
    fileName = "NewDamageableObject", 
    menuName = "Hearthsoil/Damageable Object")]
public class DamageableObjectData : ScriptableObject
{
    [Header("Hit Parameters")]
    [Min(1)] public int hitsToComplete = 3;

    [Header("Exertion")]
    [Min(0f)] public float exertionMultiplier = 1f;
}
