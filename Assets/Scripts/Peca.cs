using System;
using UnityEngine;
using UnityEngine.UI;

public class Peca : MonoBehaviour
{
    [SerializeField] private AudioClip somMoverPeca;
    [SerializeField] private float volumeMoverPeca = 1.0f;

    [SerializeField] private AudioClip somRodarPeca;
    [SerializeField] private float volumeRodarPeca = 1.0f;

    public event Action OnChanged;
    public event Func<Vector3, int> OnRelease;
    public event Action<int, int> SwapPieces;
    
    public int indiceAtual;
    public int indiceCorreto;
    public bool posicaoCorreta;

    private Peca _outraPeca;
    private Transform _gridLayoutGroupTransform;
    private Transform _pecaTransform;
    private GridLayoutGroup _gridLayoutGroup;
    private Camera _mainCamera;
    private Vector3 _mousePos;
    private RectTransform _pecaRectTransform;
    private bool _isDragging;

    private void Awake()
    {
        _mainCamera = Camera.main;
        _pecaRectTransform = GetComponent<RectTransform>();
        _pecaTransform = transform;
        _gridLayoutGroupTransform = _pecaTransform.parent;
        _gridLayoutGroup = _gridLayoutGroupTransform.GetComponent<GridLayoutGroup>();
    }

    private void OnEnable()
    {
        indiceAtual = transform.GetSiblingIndex();
    }

    private void FixedUpdate()
    {
        /*
        print($"Indice correto: {indiceCorreto.ToString()}");
        print($"Indice atual: {indiceAtual.ToString()}");
        print($"Rotacao: {Mathf.Abs(transform.rotation.eulerAngles.z).ToString()}");
        string pecaName = gameObject.name;
        int pecaIndex = pecaName[pecaName.Length - 1] - '0';
        print($"PECA INDEX CERTO REAL: {pecaIndex.ToString()}");*/
        
        if (indiceCorreto == indiceAtual &&
            Mathf.Abs(transform.rotation.eulerAngles.z) <= 0.01f)
        {
            posicaoCorreta = true;
        }
        else
        {
            posicaoCorreta = false;
        }
    }

    public void ClickDown()
    {
        if (_isDragging) return;
        if (QuebraCabeca.ganhou) return;

        //print(transform.GetSiblingIndex());
        _pecaRectTransform.Rotate(0f, 0f, 90f);

        if (AudioManager.Instance)
            AudioManager.Instance.PlaySoundEffect(somRodarPeca, volumeRodarPeca);

        OnChanged?.Invoke();
    }

    public void ClickDrag()
    {
        if (!_isDragging)
        {
            _isDragging = true;
            indiceAtual = transform.GetSiblingIndex();
            _gridLayoutGroup.enabled = false;
            //print($"variavel indice click drag {_indice}");
            transform.SetSiblingIndex(8);
        }
        _mousePos = new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0f);
        
        if (_mainCamera)
        {
            Vector3 objPosition = _mainCamera.ScreenToWorldPoint(_mousePos);
            objPosition.z = 0f;
            _pecaRectTransform.position = objPosition;
        }

        //OnChanged?.Invoke(this);
    }

    public void EndDrag()
    {
        _isDragging = false;

        if (OnRelease != null)
        {
            transform.SetSiblingIndex(indiceAtual);
            //print($"variavel indice end drag {_indice}");
            //print($"endereco de origem: {transform.GetSiblingIndex().ToString() }");
            int indexDestiny = OnRelease.Invoke(_mousePos);
                    
            //print($"endereco de destino: { indexDestiny.ToString() }");

            if (indexDestiny != -1)
            {
                SwapPieces?.Invoke(indiceAtual, indexDestiny);
                var auxiliar = indiceAtual;
                indiceAtual = indexDestiny;
                _outraPeca = transform.parent.GetChild(auxiliar).GetComponent<Peca>();
                _outraPeca.indiceAtual = auxiliar;
            }
            else
            {
                transform.SetSiblingIndex(indiceAtual);
            }

            if (AudioManager.Instance)
                AudioManager.Instance.PlaySoundEffect(somMoverPeca, volumeMoverPeca);
            
            //LayoutRebuilder.ForceRebuildLayoutImmediate(_gridLayoutGroupRectTransform);
        }
        else
        {
            Debug.LogWarning("OnRelease is NULL", this);
        }
        
        _gridLayoutGroup.enabled = true;
    }
}
