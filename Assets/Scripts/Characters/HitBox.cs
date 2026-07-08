using UnityEngine;

public class CharacterHitbox : MonoBehaviour
{
    public BaseCharacter Owner { get; private set; }

    private void Awake()
    {
        Owner = GetComponentInParent<BaseCharacter>();
    }
}