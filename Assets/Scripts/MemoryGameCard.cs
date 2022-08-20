using UnityEngine;
using TMPro;
using UnityEngine.UI;

public enum CardType
{
    Photo,
    Name,
};

public class MemoryGameCard : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI text;
    [SerializeField] Image image;
    [SerializeField] Button button;
    public Animal animal;
    public CardType type;
    private Sprite back;
    


    public void Initialize(Animal animal, CardType type, Sprite cardBack)
    {
        this.animal = animal;
        this.type = type;
        this.back = cardBack;
    
        text.SetText(animal.name);
        Hide();
    }

    public void Show()
    {
        if (type == CardType.Photo)
        {
            image.sprite = animal.cardWithImage;
        }
        else
        {
            image.sprite = animal.cardWithName;
            text.gameObject.SetActive(true);
        }
    }

    public void Hide()
    {
        text.gameObject.SetActive(false);
        image.sprite = back;                                                                                                                                    
    }

    public void ShowCompleteCard()
    {
        text.gameObject.SetActive(true);
        image.sprite = animal.cardWithImage;
    }
}
