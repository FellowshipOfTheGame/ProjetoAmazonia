using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
using System.IO;
#endif

[CreateAssetMenu(fileName = "MandatoryStops", menuName = "ScriptableObjects/MandatoryStops")]
public class MandatoryStops : ScriptableObject
{
    [Header("Data")]
    public List<MandatoryStopTopic> content;

#if UNITY_EDITOR
    [Space(5)]
    [Header("Reference Finder Tool Settings")]
    public string mandatoryStopsDataFolderPath = "Assets/ScriptableObjects/ParadasObrigatorias";
#endif

    public MandatoryStopTopic GetRandomTopic()
    {
        int rand;

        bool hasUnusedTopic = false;
        foreach (var topic in content)
        {
            if (!topic.used)
            {
                hasUnusedTopic = true;
                break;
            }
        }
        
        if (!hasUnusedTopic)
            foreach (var topic in content)
                topic.used = false;

        do 
        {
            rand = Random.Range(0, content.Count);
        } while (content[rand].used);

        return content[rand];
    }

    
#if UNITY_EDITOR
    [ContextMenu("Find All References")]
    public void FindAllReferences()
    {
        content = new List<MandatoryStopTopic>();
        
        string[] mandatoryStopFolder = Directory.GetDirectories(mandatoryStopsDataFolderPath);
        foreach (var folder in mandatoryStopFolder)
        {
            string[] mandatoryStopFiles = Directory.GetFiles(folder, "*.asset"); 
            foreach (var file in mandatoryStopFiles)
            {
                var mandatoryStopTopic = (MandatoryStopTopic)AssetDatabase.LoadAssetAtPath(file, typeof(MandatoryStopTopic));
                if (mandatoryStopTopic)
                    content.Add(mandatoryStopTopic);
            }
        }
    }
#endif

    [ContextMenu("Reset Used Flags")]
    public void ResetUsedFlags()
    {
        foreach (var topic in content)
        {
            topic.used = false;
#if UNITY_EDITOR
            EditorUtility.SetDirty(topic);
#endif
        }
    }   
}
