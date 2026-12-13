using UnityEngine;

public class PageManager : MonoBehaviour
{
    public GameObject[] pages;
    private int index = 0;
    public GameObject ttPage;

    public void NextPage()
    {
        if (index < pages.Length - 1)
        {
            pages[index].SetActive(false);
            index++;
            pages[index].SetActive(true);
        }
    }

    public void PreviousPage()
    {
        if (index > 0)
        {
            pages[index].SetActive(false);
            index--;
            pages[index].SetActive(true);
        }
    }
    public void CloseTutorial()
    {
        ttPage.SetActive(false);
    }
}