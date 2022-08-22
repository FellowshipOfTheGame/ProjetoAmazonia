using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DisableOnWebGL : MonoBehaviour
{
#if UNITY_WEBGL
    private void Awake() 
    {
        this.gameObject.SetActive(false);
    }
#endif
}