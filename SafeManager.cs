using System.Collections;
using UnityEngine;

public class SafeManager : MonoBehaviour
{
    public RotateObj sd;
    public ButtonManager bm;
    public Animator anim;
    public float dialCount;
    [Header("Dial Difficulty")]
    public bool easyDial;
    public bool intermediateDial;
    public bool hardDial;

    void Start()
    {

    }

    void Update()
    {
        AnimHandler();
        DialsLeft();
    }
    void AnimHandler()
    {
        if (bm.openTime)
        {
            if (easyDial && sd.safeIsUnlocked)
            {
                anim.SetBool("Easy Opening", true);
            }
            else if (intermediateDial && sd.safeIsUnlocked)
            {
                anim.SetBool("Intermediate Opening", true);
            }
            else if (hardDial && sd.safeIsUnlocked)
            {
                anim.SetBool("Hard Opening", true);
            }
        }
        bm.anim.SetBool("isEasy", easyDial);
        bm.anim.SetBool("isIntermediate", intermediateDial);
        bm.anim.SetBool("isHard", hardDial);
        anim.SetBool("isEasy", easyDial);
        anim.SetBool("isIntermediate", intermediateDial);
        anim.SetBool("isHard", hardDial);
    }
    void DialsLeft()
    {
        if (dialCount > 0)
        {
            sd.safeIsUnlocked = false;
        }
        else if (dialCount <= 0)
        {
            sd.safeIsUnlocked = true;
        }
    }
}