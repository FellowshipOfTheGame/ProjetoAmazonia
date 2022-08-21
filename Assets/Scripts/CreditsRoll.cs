using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CreditsRoll : MonoBehaviour
{
    [SerializeField] float speed;
    [SerializeField] RectTransform rectTransform;
    private Vector3 _initialPosition;
    [SerializeField] float upperLimitPosition;
    [SerializeField] float resetYPosition;
    
    private void Awake() 
    {
        _initialPosition = rectTransform.position;
    }

    private void OnEnable() 
    {
        rectTransform.position = _initialPosition;
    }

    private void OnDisable() 
    {
        rectTransform.position = _initialPosition;
    }

    private void Update() 
    {
        rectTransform.position += Vector3.up * speed * Time.deltaTime;

        if (rectTransform.position.y > upperLimitPosition)
            rectTransform.position = new Vector3(_initialPosition.x, resetYPosition, _initialPosition.z);
    }

}