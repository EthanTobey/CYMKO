using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingPoster : MonoBehaviour
{

    [SerializeField] private Material grayMat;
    [SerializeField] private Material cyanMat;
    [SerializeField] private Material yellowMat;
    [SerializeField] private Material magentaMat;

    public float speedX = 0.1f;
    public float speedY = 0;
    public float delay = 2f;
    private float currentOffsetX;
    private float currentOffsetY;
    private Material rendererMat;

    // Start is called before the first frame update
    void Start()
    {
        rendererMat = this.GetComponent<Renderer>().material;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        StartCoroutine(MovePosterTexture());
    }

    private IEnumerator MovePosterTexture(){
        yield return new WaitForSeconds(delay);
        currentOffsetX = rendererMat.mainTextureOffset.x + Time.deltaTime * speedX;
        currentOffsetY = rendererMat.mainTextureOffset.y + Time.deltaTime * speedY;
        
        rendererMat.SetTextureOffset("_MainTex", new Vector2(currentOffsetX, currentOffsetY));
    }
}
