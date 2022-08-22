using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimalAnimation : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] float minTime, maxTime;


    [SerializeField] string[] eventAnimations;

    private void Awake() 
    {
        if (animator == null)
            animator = GetComponent<Animator>();
    }

    private void OnEnable() 
    {
        StartCoroutine(PlayEventAnimation());
    }

    private IEnumerator PlayEventAnimation()
    {
        if (eventAnimations.Length == 0)
            yield break;

        float waitTime = Random.Range(minTime, maxTime);
        yield return new WaitForSeconds(waitTime);

        int animation = Random.Range(0, eventAnimations.Length);
        animator.Play(eventAnimations[animation]);

        StartCoroutine(PlayEventAnimation());
    }


    private void OnDisable() 
    {
        StopAllCoroutines();    
    }

}
