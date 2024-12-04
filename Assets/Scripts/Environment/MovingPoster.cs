using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingPoster : MonoBehaviour {

    [SerializeField] private Material grayMat;
    [SerializeField] private Material cyanMat;
    [SerializeField] private Material yellowMat;
    [SerializeField] private Material magentaMat;

    [SerializeField] private GameObject blackCartridge;
    [SerializeField] private GameObject cyanCartridge;
    [SerializeField] private GameObject yellowCartridge;
    [SerializeField] private GameObject magentaCartridge;

    public float speedX = 0.1f;
    public float speedY = 0;
    public float delay = 2f;
    private float currentOffsetX;
    private float currentOffsetY;
    private Renderer rendererMat;

    // Start is called before the first frame update
    void Start() {
        rendererMat = this.GetComponent<Renderer>();
        
        blackCartridge.SetActive(true);
        cyanCartridge.SetActive(false);
        yellowCartridge.SetActive(false);
        magentaCartridge.SetActive(false);
        
        if (StaticGameState.colorsUnlocked < 1){
            rendererMat.material = grayMat;

        } else if (StaticGameState.colorsUnlocked < 2){
            cyanCartridge.SetActive(true);

            rendererMat.material = cyanMat;

        } else if (StaticGameState.colorsUnlocked < 3){
            cyanCartridge.SetActive(true);
            yellowCartridge.SetActive(true);

            rendererMat.material = yellowMat;
            
        } else {
            cyanCartridge.SetActive(true);
            yellowCartridge.SetActive(true);
            magentaCartridge.SetActive(true);

            rendererMat.material = magentaMat;
        }

        StartCoroutine(MovePosterTexture());
    }

    private IEnumerator MovePosterTexture(){
        while (true) {
            currentOffsetX = rendererMat.material.mainTextureOffset.x + Time.deltaTime * speedX;
            currentOffsetY = rendererMat.material.mainTextureOffset.y + Time.deltaTime * speedY;
            rendererMat.material.SetTextureOffset("_MainTex", new Vector2(currentOffsetX, currentOffsetY));
            yield return new WaitForSeconds(delay);
        }
    }
}
