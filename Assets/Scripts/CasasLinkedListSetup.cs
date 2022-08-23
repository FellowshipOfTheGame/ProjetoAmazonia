#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

public class CasasLinkedListSetup : MonoBehaviour
{
    [ContextMenu("Generate linked list")] 
    public void GenerateLikedList()
    {
        Casa lastCasa = null;
        Casa casa = null;
        foreach (Transform child in transform)
        {
            casa = child.GetComponent<Casa>();
            if (lastCasa != null)
            {
                lastCasa.proxima = casa;
                casa.anterior = lastCasa;
            }

            lastCasa = casa;
            EditorUtility.SetDirty(casa);
        }
    }
}
#endif