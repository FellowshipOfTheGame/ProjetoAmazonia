using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
using System.IO;
#endif

[CreateAssetMenu(fileName = "CuriosidadesContent", menuName = "ScriptableObjects/CuriosidadesContent")]
public class CuriosidadesContent : ScriptableObject
{
    [Header("Data")]
    public List<CuriosidadeScriptableObject> content;

#if UNITY_EDITOR
    [Space(5)]
    [Header("Reference Finder Tool Settings")]
    public string curiosidadeDataFolderPath = "Assets/ScriptableObjects/Curiosidades";
#endif

    public CuriosidadeScriptableObject GetRandomCuriosity()
    {
        return content[Random.Range(0, content.Count)];
    }

#if UNITY_EDITOR
    [ContextMenu("Find All References")]
    public void FindAllReferences()
    {
        content = new List<CuriosidadeScriptableObject>();
        
        string[] curiosidadeFolder = Directory.GetDirectories(curiosidadeDataFolderPath);
        foreach (var folder in curiosidadeFolder)
        {
            string[] curiosidadeFiles = Directory.GetFiles(folder, "*.asset"); 
            foreach (var file in curiosidadeFiles)
            {
                var curiosidade = (CuriosidadeScriptableObject)AssetDatabase.LoadAssetAtPath(file, typeof(CuriosidadeScriptableObject));
                if (curiosidade)
                    content.Add(curiosidade);
            }
        }
    }
#endif
}
