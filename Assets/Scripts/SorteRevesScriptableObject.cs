using UnityEngine;

[CreateAssetMenu(fileName = "SorteOuReves", menuName = "ScriptableObjects/SorteOuReves")]
public class SorteRevesScriptableObject : ScriptableObject
{
    [TextArea] public string texto;
    public int casasAndadas;

    public string GetEventTypeText()
    {
        if (casasAndadas > 0)
            return "Sorte";
        else if (casasAndadas < 0)
            return "Revés";
        else
            return "Neutro";

    }

    public string GetResult()
    {
        if (casasAndadas > 0)
            return $"Avance {casasAndadas} casa{(casasAndadas == 1 ? "" : "s")}.";
        else if (casasAndadas < 0)
            return $"Recue {Mathf.Abs(casasAndadas)} casa{(casasAndadas == 1 ? "" : "s")}.";
        else
            return "Permaneça onde está.";
    }
}
