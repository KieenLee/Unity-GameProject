using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class Treasue : MonoBehaviour
{
    [SerializeField] private GameObject uiCollectCoin;
    [SerializeField] private GameObject uiCollectDame;
    [SerializeField] private GameObject uiCollectHp;
    [SerializeField] private GameObject treasuleModel;
    [SerializeField] private GameObject openTreasue;
    [SerializeField] private GameObject closeTreasue;
    public IEnumerator Start()
    {
        yield return new WaitForSeconds(5);
        while (true)
        {
            treasuleModel.SetActive(true);
            treasuleModel.transform.localPosition = new Vector3(Random.Range(-5f, 5f), Random.Range(-5f, 5f), 0);

            yield return new WaitForSeconds(10);
            treasuleModel.SetActive(false);
            yield return new WaitForSeconds(10);
        }
    }
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            openTreasue.SetActive(true); 
            closeTreasue.SetActive(false);
            AudioManager.Instance.PlayTreasureSound();

            int value =  Random.Range(1, 3);
            switch(value)
            {
                case 1:
                    // add hp
                    uiCollectHp.SetActive(true);
                    break;
                case 2:
                    // add damage
                    uiCollectDame.SetActive(true);
                    break;
            }
            StartCoroutine(OffUICollect());
        }
    }
    public IEnumerator OffUICollect()
    {
        yield return new WaitForSeconds(3);
        uiCollectCoin.SetActive(false);
        uiCollectDame.SetActive(false);
        uiCollectHp.SetActive(false);
        treasuleModel.SetActive(false);

        openTreasue.SetActive(false); closeTreasue.SetActive(true);

    }
}
