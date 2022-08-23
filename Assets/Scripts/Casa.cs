using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class Casa : MonoBehaviour
{

    [Header("Caminho padrão")]
    public Casa anterior;
    public Casa proxima;

    [SerializeField] Sprite spriteComGraminha;
    [SerializeField] Sprite spriteSemGraminha;
    [SerializeField] bool onWater;


    [Space(5)]

    [Header("Atalho")]
    public bool bifurcacao;
    public Casa atalho;

    [Space(5)]

    [Header("Função da casa")]
    public EstadoMinigame tipoDaCasa;
    

    [Space(5f)]
    [SerializeField] Sprite usedSprite;
    [SerializeField] Sprite usedSpriteGraminha;

    public HashSet<Movimento> playersWhoWereStopped = new HashSet<Movimento>();
    private bool graminha;

    SpriteRenderer sr;
    private void Awake() 
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            graminha = !(Random.Range(0, 2) == 1 || onWater);
            sr.sprite =  graminha ? spriteSemGraminha : spriteComGraminha;
        }
    }

    public void SetUsed()
    {
        if (sr != null)
            sr.sprite = graminha ? usedSpriteGraminha : usedSprite;
    }

}
