using System.Collections;
using UnityEngine;

public class AnimalAnimation : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] float minTime, maxTime;


    [SerializeField] string[] eventAnimations;
    
    private int lastAnimation;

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
        while (true)
        {
            if (eventAnimations.Length == 0)
                yield break;

            float waitTime = Random.Range(minTime, maxTime);
            yield return new WaitForSeconds(waitTime);

            int animation = Random.Range(0, eventAnimations.Length);
            
            if (animation == lastAnimation)
                animation = (animation + 1) % eventAnimations.Length;
            
            animator.Play(eventAnimations[animation]);
            lastAnimation = animation;
        }
    }


    private void OnDisable() 
    {
        StopAllCoroutines();    
    }
}
