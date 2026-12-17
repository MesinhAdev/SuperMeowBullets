using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Unity.VisualScripting;

public class DialogController : MonoBehaviour
{
    [SerializeField] float timePerLetter;
  [SerializeField] TextMeshProUGUI TextDialog;

  private string[] pages;
  private int currentPage;

  private bool finalizePage = false;

  private IEnumerator routineDitar;

    void Start()
    {
        routineDitar = Ditar();
    }

    void Update()
    {
        if(Input.GetKeyDown("e"))
        {
            NextPage();
        }
    }

    void NextPage()
    {
        if (finalizePage)
        {
            currentPage++;
            if(currentPage >= pages.Length)
            {
                EndDialog();
                return;
            }
            routineDitar = Ditar();
            StartCoroutine(routineDitar);
        }
        else
        {
            finalizePage = true;
            TextDialog.text = pages[currentPage];
            StopCoroutine(routineDitar);
        }
    }
    void EndDialog()
    {
        StopCoroutine(routineDitar);
        gameObject.SetActive(false);

    }

    public void OpenDialog(string[] pages)
  {
    if (gameObject.activeInHierarchy)
    return;

    gameObject.SetActive(true);
    this.pages = pages;
    currentPage = 0;
    finalizePage = false;
    routineDitar = Ditar();
    StartCoroutine(routineDitar);
  }


    IEnumerator Ditar()
    {
        var page = pages[currentPage];
        TextDialog.text = "";
        finalizePage = false;

        foreach(var letter in page)
        {
            TextDialog.text += letter;
            yield return new WaitForSeconds(timePerLetter);
        }

        finalizePage = true;
    }
}
