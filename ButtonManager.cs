using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ButtonManager : MonoBehaviour
{
    public Animator anim;
    public RotateObj sd;
    public bool clicked;
    public PolygonCollider2D pc2d;
    public bool openTime = false;
    public GameObject crank;
    public GameObject dial;
    public GameObject numbers;
    public ParticleSystem ps;
    public AudioSource aS;
    public AudioClip aC;
    public GameObject c;
    public GameObject pauseMenu;
    [Header("Dial Difficulty")]
    public bool easyDial;
    public bool intermediateDial;
    public bool hardDial;

    public void OnMouseDown()
    {
        print("Mouse Go BRRRRRRR");
        if (!sd.safeIsUnlocked || clicked) return;
        clicked = true;
        AnimationManager();
    }
    public void AnimationManager()
    {
        if (easyDial && sd.safeIsUnlocked && clicked)
        {
            anim.SetBool("Open Easy", true);
            openTime = true;
            StartCoroutine(OpenedSafe());
        }
        else if (intermediateDial && sd.safeIsUnlocked && clicked)
        {
            anim.SetBool("Open Intermediate", true);
            openTime = true;
            StartCoroutine(OpenedSafe());
        }
        else if (hardDial && sd.safeIsUnlocked && clicked)
        {
            anim.SetBool("Open Hard", true);
            openTime = true;
            StartCoroutine(OpenedSafe());
        }
    }
    public IEnumerator OpenedSafe()
    {
        aS.PlayOneShot(aC);
        yield return new WaitForSeconds(1);
        crank.SetActive(false);
        dial.SetActive(false);
        numbers.SetActive(false);
        new WaitForSeconds(3);
        print("UNGA BUNGA");
        ps.Play();
        new WaitForSeconds(1);
        c.SetActive(true);
    }
}