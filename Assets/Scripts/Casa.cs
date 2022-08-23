using UnityEngine;
using System.Collections.Generic;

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
    private bool _graminha;

    SpriteRenderer _spriteRenderer;
    private void Awake() 
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        
        if (!_spriteRenderer) return;
        _graminha = !(Random.Range(0, 2) == 1 || onWater);
        _spriteRenderer.sprite =  _graminha ? spriteSemGraminha : spriteComGraminha;
    }

    public void SetUsed()
    {
        if (_spriteRenderer)
            _spriteRenderer.sprite = _graminha ? usedSpriteGraminha : usedSprite;
    }
}
