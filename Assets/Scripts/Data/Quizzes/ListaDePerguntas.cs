using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
using System.IO;
#endif


[CreateAssetMenu(fileName = "ListaDePerguntas", menuName = "ScriptableObjects/ListaDePerguntas")]
public class ListaDePerguntas : ScriptableObject
{
    [Header("Data")]
    public List<PerguntaDeAlternativas> perguntasAlternativas;
    public List<PerguntaVF> perguntasVF;

#if UNITY_EDITOR
    [Space(5)]
    [Header("Reference Finder Tool Settings")]
    public string perguntasDataFolderPath = "Assets/ScriptableObjects/Quizzes";
#endif

#if UNITY_EDITOR
    [ContextMenu("Find All References")]
    public void FindAllReferences()
    {
        perguntasAlternativas = new List<PerguntaDeAlternativas>();
        perguntasVF = new List<PerguntaVF>();
        
        string[] perguntaFolders = Directory.GetDirectories(perguntasDataFolderPath);
        foreach (var folder in perguntaFolders)
        {
            string[] perguntaFiles = Directory.GetFiles(folder, "*.asset"); 
            foreach (var file in perguntaFiles)
            {
                var perguntaVF = (PerguntaVF)AssetDatabase.LoadAssetAtPath(file, typeof(PerguntaVF));
                if (perguntaVF)
                    perguntasVF.Add(perguntaVF);
                else
                {
                    var perguntaAlt = (PerguntaDeAlternativas)AssetDatabase.LoadAssetAtPath(file, typeof(PerguntaDeAlternativas));
                    if (perguntaAlt)
                        perguntasAlternativas.Add(perguntaAlt);
                }
                    
            }
        }
    }
#endif
}
