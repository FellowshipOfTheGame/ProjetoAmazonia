using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

[CreateAssetMenu(fileName = "Mandatory Stop Topic", menuName = "ScriptableObjects/MinigameContent/MandatoryStop Topic")]
public class MandatoryStopTopic : ScriptableObject
{
    public string title;
    public VideoClip video;
    public string videoURL;
    public Sprite image;
    public bool used;


    public List<PerguntaDeAlternativas> questions;

    public PerguntaDeAlternativas GetRandomQuestion()
    {
        return questions[Random.Range(0, questions.Count)];
    }

}
