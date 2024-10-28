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
        screen.color = new Color(255, 255, 255, 1f);
        StartCoroutine(_fadeOut());
    }

    public void FadeIn(){
        screen.color = new Color(255, 255, 255, 0f);
        StartCoroutine(_fadeIn());
    }

    private IEnumerator _fadeOut(){
        yield return new WaitForSeconds(0.2f);
        for (float t = 0; t < StaticGameState.transitionDuration; t += Time.deltaTime){
            float alpha = Mathf.Lerp(1, 0, t / StaticGameState.transitionDuration);
            screen.color = new Color(255, 255, 255, alpha);
            yield return null;
        }
        Destroy(this.gameObject);
        // Ensure it's fully transparent at the end
        
    }

    private IEnumerator _fadeIn(){
        for (float t = 0; t < StaticGameState.transitionDuration; t += Time.deltaTime){
            float alpha = Mathf.Lerp(0, 1, t / StaticGameState.transitionDuration);
            screen.color = new Color(255, 255, 255, alpha);
            yield return null;
        }
    }
}
