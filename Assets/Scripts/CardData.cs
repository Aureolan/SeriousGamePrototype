using UnityEngine;

[CreateAssetMenu(fileName = "NewCard", menuName = "Card System/Card Data")]
public class CardData : ScriptableObject
{
    public string cardName;
    [TextArea] public string description;

    public int moveX; // +1 saða, -1 sola, vs.
    public int moveY;
    public int healthChange; // +HP veya -HP gibi etkiler

    public Sprite icon; // Kart görseli istenirse
}