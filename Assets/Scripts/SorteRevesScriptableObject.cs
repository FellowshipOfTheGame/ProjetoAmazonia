using UnityEngine;

[CreateAssetMenu(fileName = "SorteOuReves", menuName = "ScriptableObjects/SorteOuReves")]
public class SorteRevesScriptableObject : ScriptableObject
{
    [TextArea] public string texto;
    public int casasAndadas;
    public Sprite sprite;

    public string GetEventTypeText()
    {
        if (casasAndadas > 0)
            return "Sorte";
        return casasAndadas < 0 ? "Revés" : "Neutro";
    }

    public string GetResult()
    {
        if (casasAndadas > 0)
            return $"Avance {casasAndadas} casa{(casasAndadas == 1 ? "" : "s")}.";
        return casasAndadas < 0 ? $"Recue {Mathf.Abs(casasAndadas)} casa{(casasAndadas == 1 ? "" : "s")}." : "Permaneça onde está.";
    }
}
