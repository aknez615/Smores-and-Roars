using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterSelected : MonoBehaviour
{
    public static bool SpinoSelected = false;
    public static bool DilophSelected = false;
    public static bool HasSelected = false;

    public static void SelectSpino()
    {
        SpinoSelected = true;
        HasSelected = true;
    }

    public static void SelectDiloph()
    {
        DilophSelected = true;
        HasSelected = true;
    }
}
