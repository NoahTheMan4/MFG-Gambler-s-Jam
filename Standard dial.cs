using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class RotateObj : MonoBehaviour
{
    public ButtonManager bm;
    public SafeManager sm;

    [Header("Dial Difficulty")]
    public bool easyDial;
    public bool intermediateDial;
    public bool hardDial;

    private bool passedTarget = false;
    private Camera myCam;
    private Vector3 screenPos;
    private float angleOffset;

    [Header("Audio Settings")]
    public AudioClip soundEffect1;
    public AudioClip soundEffect2;
    public AudioClip soundEffect3;
    public AudioSource audioSource1;
    public AudioSource audioSource2;
    public AudioSource audioSource3;

    private float holdTimer = 0f;
    public float requiredHoldTime = 0.4f;
    public int rotatedNum;
    private int lastRotatedNum;
    private int currentDirection = 0;
    public int ticksTurned = 0;
    public int comboNum;
    public int[] combination;
    public int[] requiredDirections;
    public int[] requiredTurns;
    public int currentNum = 0;
    public bool isUnlocked;
    public bool safeIsUnlocked;

    private void Start()
    {
        if (!easyDial && !intermediateDial && !hardDial)
        {
            easyDial = true;
        }
        audioSource1 = GetComponent<AudioSource>();
        audioSource2 = GetComponent<AudioSource>();
        audioSource3 = GetComponent<AudioSource>();
        myCam = Camera.main;
        combination = new int[comboNum];
        requiredDirections = new int[comboNum];
        requiredTurns = new int[comboNum];
        for (int i = 0; i < comboNum; i++)
        {
            combination[i] = Random.Range(0, 100);
            if (i > 0)
            {
                if (combination[i] == combination[i - 1])
                {
                    combination[i] = (combination[i] + 1) % 100;
                }
            }
            if (i % 2 == 0)
            {
                requiredDirections[i] = 1;
            }
            else
            {
                requiredDirections[i] = -1;
            }
            requiredTurns[i] = (comboNum - 1) - i;
        }
    }

    private void OnMouseDown()
    {
        if (isUnlocked) return;
        screenPos = myCam.WorldToScreenPoint(transform.position);
        Vector2 vec3 = Input.mousePosition - screenPos;
        angleOffset = (Mathf.Atan2(transform.right.y, transform.right.x) - Mathf.Atan2(vec3.y, vec3.x)) * Mathf.Rad2Deg;
        lastRotatedNum = rotatedNum;
    }
    private void OnMouseDrag()
    {
        if (isUnlocked) return;
        Vector2 vec3 = Input.mousePosition - screenPos;
        float angle = Mathf.Atan2(vec3.y, vec3.x) * Mathf.Rad2Deg;
        transform.eulerAngles = new Vector3(0, 0, angle + angleOffset);
        rotatedNum = Mathf.RoundToInt((360f - transform.eulerAngles.z) / 3.6f) % 100;
        transform.eulerAngles = new Vector3(0, 0, -rotatedNum * 3.6f);
        if (rotatedNum != lastRotatedNum)
        {
            int delta = rotatedNum - lastRotatedNum;
            if (delta < -50)
            {
                delta += 100;
            }
            if (delta > 50)
            {
                delta -= 100;
            }
            int stepDir = delta > 0 ? 1 : -1;
            if (stepDir != currentDirection)
            {
                currentDirection = stepDir;
                ticksTurned = 0;
                passedTarget = false;
            }
            ticksTurned += Mathf.Abs(delta);

            int dist = Mathf.Abs(rotatedNum - combination[currentNum]);
            if (dist > 50) dist = 100 - dist;
            if (currentDirection == requiredDirections[currentNum] && ticksTurned >= requiredTurns[currentNum] * 100 && rotatedNum == combination[currentNum])
            {
                passedTarget = true;
                audioSource2.PlayOneShot(soundEffect2);
                lastRotatedNum = rotatedNum;
            }
            else if (passedTarget)
            {
                if (intermediateDial || hardDial)
                {
                    currentNum = 0;
                    ticksTurned = 0;
                }
                passedTarget = false;
                if (easyDial)
                {
                    audioSource1.PlayOneShot(soundEffect1);
                }
                else if (intermediateDial)
                {
                    if (currentDirection == requiredDirections[currentNum] && ticksTurned >= requiredTurns[currentNum] * 100 && dist <= 10)
                    {
                        audioSource3.PlayOneShot(soundEffect3);
                    }
                }
                lastRotatedNum = rotatedNum;
            }
            else
            {
                if (easyDial)
                {
                    audioSource1.PlayOneShot(soundEffect1);
                }
                else if (intermediateDial)
                {
                    if (currentDirection == requiredDirections[currentNum] && ticksTurned >= requiredTurns[currentNum] * 100 && dist <= 10)
                    {
                        audioSource3.PlayOneShot(soundEffect3);
                    }
                    else
                    {
                        audioSource1.PlayOneShot(soundEffect1);
                    }
                }
                lastRotatedNum = rotatedNum;
            }
        }

        if (currentDirection == requiredDirections[currentNum] && ticksTurned >= requiredTurns[currentNum] * 100 && rotatedNum == combination[currentNum])
        {
            holdTimer = holdTimer += Time.deltaTime;
            if (holdTimer >= requiredHoldTime)
            {
                passedTarget = false;
                currentNum++;
                ticksTurned = 0;
                holdTimer = 0f;
                if (currentNum >= combination.Length)
                {
                    sm.dialCount = sm.dialCount - 1;
                    isUnlocked = true;
                    return;
                }
            }

        }
        else
        {
            holdTimer = 0f;
        }
    }
    private void OnMouseUp()
    {
        if (isUnlocked) return;
        holdTimer = 0f;
    }
}