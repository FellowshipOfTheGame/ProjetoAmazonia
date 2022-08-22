using UnityEngine;

[CreateAssetMenu(fileName = "Pergunta", menuName = "ScriptableObjects/Pergunta")]
public class PerguntaDeAlternativas : ScriptableObject
{
    [TextArea] public string pergunta;
    [TextArea] public string[] respostas;
    public int respostaCorreta;
    public Sprite image;
}
