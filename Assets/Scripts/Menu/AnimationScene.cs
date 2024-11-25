using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


public class AnimationScene : MonoBehaviour
{

    [SerializeField] Sprite[] imageList;
    [SerializeField] float imageDuration = 2f;
    [SerializeField] float fadeDuration = 0.5f;
    private Image component;
    [SerializeField] Image screen;

    // Start is called before the first frame update
    void Start()
    {
        this.component = this.GetComponent<Image>();
        StartCoroutine(_fadeIn());
        StartCoroutine(CycleImages());
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
            Continue();
    }
    
    void Continue(){
        SceneManager.LoadScene("Hub");
    }

    private IEnumerator CycleImages(){
        foreach (Sprite i in imageList){
            component.sprite = i;
            StartCoroutine(_fadeOut());
            yield return new WaitForSeconds(imageDuration);
            StartCoroutine(_fadeIn());
        }
        Continue();
    }

    private IEnumerator _fadeOut(){
        for (float t = 0; t < fadeDuration; t += Time.deltaTime){
            float alpha = Mathf.Lerp(1, 0, t / fadeDuration);
            screen.color = new Color(255, 255, 255, alpha);
            yield return null;
        }
        
    }

    private IEnumerator _fadeIn(){
        for (float t = 0; t < fadeDuration; t += Time.deltaTime){
            float alpha = Mathf.Lerp(0, 1, t / fadeDuration);
            screen.color = new Color(255, 255, 255, alpha);
            yield return null;
        }
    }
}
