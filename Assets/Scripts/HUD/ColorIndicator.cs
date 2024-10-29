using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ColorIndicator : MonoBehaviour
{
    [SerializeField] Sprite cyanHeart;
    [SerializeField] Sprite yellowHeart;
    [SerializeField] Sprite magentaHeart;
    [SerializeField] Sprite grayHeart;
    private Image heart;
    
    // Start is called before the first frame update
    void Start()
    {
        this.heart = this.transform.GetChild(0).gameObject.GetComponent<Image>();
    }

    // Update is called once per frame
    public void UpdateColor(ColorStates color) {
        switch(color){
            case ColorStates.cyan:
                heart.sprite = cyanHeart;
                break;
            case ColorStates.yellow:
                heart.sprite = yellowHeart;
                break;
            case ColorStates.magenta:
                heart.sprite = magentaHeart;
                break;
            default:
                heart.sprite = grayHeart;
                break;
        }
    }
}
