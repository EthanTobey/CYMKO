using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColorManager : MonoBehaviour

{

    public enum ColorState
    {
        Cyan,
        Yellow,
        Magenta
    }

    private Renderer render;
    private ColorState currentState;

}
