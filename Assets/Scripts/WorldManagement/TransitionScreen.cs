using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class TransitionScreen : MonoBehaviour
{
    private Image screen;

    void Awake(){
        screen = this.GetComponent<Image>();
    }

    public void FadeOut(){
        screen.color = new Color(255, 255, 255, 1);
        StartCoroutine(_fadeOut());
    }

    public void FadeIn(){
        screen.color = new Color(255, 255, 255, 0);
        StartCoroutine(_fadeIn());
    }

    private IEnumerator _fadeOut(){
        float duration = 1.5f;  // Duration of the fade-out

        for (float t = 0; t < duration; t += Time.deltaTime){
            float alpha = Mathf.Lerp(1, 0, t / duration);
            screen.color = new Color(255, 255, 255, alpha);
            yield return null;
        }
        this.gameObject.SetActive(false);
        // Ensure it's fully transparent at the end
        
    }

    private IEnumerator _fadeIn(){
        float duration = 1.5f;  // Duration of the fade-out

        for (float t = 0; t < duration; t += Time.deltaTime){
            float alpha = Mathf.Lerp(0, 1, t / duration);
            screen.color = new Color(255, 255, 255, alpha);
            yield return null;
        }
    }
}
