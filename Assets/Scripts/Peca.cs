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
    
    private Transform _gridLayoutGroupTransform;
    private GridLayoutGroup _gridLayoutGroup;
    private Camera _mainCamera;
    private Vector3 _mousePos;
    private RectTransform _pecaRectTransform;
    //private RectTransform _gridLayoutGroupRectTransform;
    private bool _isDragging;

    private void Awake()
    {
        // indiceCorreto  = transform.GetSiblingIndex();
        _mainCamera = Camera.main;
        _pecaRectTransform = GetComponent<RectTransform>();
        _gridLayoutGroupTransform = transform.parent;
        _gridLayoutGroup = _gridLayoutGroupTransform.GetComponent<GridLayoutGroup>();
        //_gridLayoutGroupRectTransform = _gridLayoutGroupTransform.gameObject.GetComponent<RectTransform>();
    }

    private void OnEnable()
    {
        //Transform transform1 = transform;
        //var transform1 = transform;
        //indiceAtual = GetSiblingIndex(transform1, transform1.parent);
        //posicaoCorreta = indiceAtual == indiceCorreto && Mathf.Abs(transform1.rotation.eulerAngles.z) <= 0.01f;
        //if (posicaoCorreta)
        //   QuebraCabeca._pecasCorretas++;
    }

    private void FixedUpdate()
    {
        print($"Indice correto: {indiceCorreto.ToString()}");
        print($"Indice atual: {indiceAtual.ToString()}");
        print($"Rotacao: {Mathf.Abs(transform.rotation.eulerAngles.z).ToString()}");
        string pecaName = gameObject.name;
        int pecaIndex = pecaName[pecaName.Length - 1] - '0';
        print($"PECA INDEX CERTO REAL: {pecaIndex.ToString()}");
        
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
            var transform1 = transform;
            indiceAtual = GetSiblingIndex(transform1, transform1.parent);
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
    private int GetSiblingIndex(Transform child, Transform parent)
    {
        for (int i = 0; i < parent.childCount; i++)
        {
            if (child == parent.GetChild(i))
                return i;
        }
        Debug.LogWarning("Child doesn't belong to this parent.");
        return -1;
    }
}
