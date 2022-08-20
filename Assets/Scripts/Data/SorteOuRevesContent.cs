using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
using System.IO;
#endif

[CreateAssetMenu(fileName = "SorteOuRevesContent", menuName = "ScriptableObjects/SorteOuRevesContent")]
public class SorteOuRevesContent : ScriptableObject
{
    [Header("Data")]
    public List<SorteRevesScriptableObject> content;

#if UNITY_EDITOR
    [Space(5)]
    [Header("Reference Finder Tool Settings")]
    public string sorteRevesDataFolderPath = "Assets/ScriptableObjects/SorteReves";
#endif

    public SorteRevesScriptableObject GetRandomSorteReves()
    {
        return content[Random.Range(0, content.Count)];
    }

    public SorteRevesScriptableObject GetRandomReves()
    {
        int rand;
        do
        {
            rand = Random.Range(0, content.Count);
        } while (content[rand].casasAndadas >= 0);

        return content[rand];
    }

    
#if UNITY_EDITOR
    [ContextMenu("Find All References")]
    public void FindAllReferences()
    {
        content = new List<SorteRevesScriptableObject>();
        
        string[] sorteRevesFolder = Directory.GetDirectories(sorteRevesDataFolderPath);
        foreach (var folder in sorteRevesFolder)
        {
            string[] sorteRevesFiles = Directory.GetFiles(folder, "*.asset"); 
            foreach (var file in sorteRevesFiles)
            {
                var sorteReves = (SorteRevesScriptableObject)AssetDatabase.LoadAssetAtPath(file, typeof(SorteRevesScriptableObject));
                if (sorteReves)
                    content.Add(sorteReves);
            }
        }
    }
#endif
}
