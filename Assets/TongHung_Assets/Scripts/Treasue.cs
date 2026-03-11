using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class Treasue : MonoBehaviour
{
    [SerializeField] public int treasureId;
    [SerializeField] private GameObject uiCollectCoin;
    [SerializeField] private GameObject uiCollectDame;
    [SerializeField] private GameObject uiCollectHp;
    [SerializeField] public GameObject treasuleModel;
    [SerializeField] private GameObject openTreasue;
    [SerializeField] private GameObject closeTreasue;

    private TreasureState state;

    private void Awake()
    {
        state = GetComponent<TreasureState>();
        if (state == null)
        {
            state = gameObject.AddComponent<TreasureState>();
        }
        state.treasuleModel = treasuleModel;
        state.treasureId = treasureId;
    }

    public IEnumerator Start()
    {
        yield return new WaitForSeconds(0.6f);

        if (state.isLoadedFromSave)
        {
            if (state.isShowingPhase)
            {
                float remainingShowTime = 5f;
                yield return new WaitForSeconds(remainingShowTime);
                treasuleModel.SetActive(false);
                state.isActive = false;
                state.isShowingPhase = false;
                yield return new WaitForSeconds(61);
            }
            else
            {
                float remainingHideTime = 5f;
                yield return new WaitForSeconds(remainingHideTime);
            }
        }
        else
        {
            yield return new WaitForSeconds(10);
        }

        while (true)
        {
            treasuleModel.SetActive(true);
            state.isActive = true;
            state.isShowingPhase = true;
            treasuleModel.transform.localPosition = new Vector3(Random.Range(-5f, 5f), Random.Range(-5f, 5f), 0);
            state.lastPosition = treasuleModel.transform.localPosition;

            yield return new WaitForSeconds(10);
            treasuleModel.SetActive(false);
            state.isActive = false;
            state.isShowingPhase = false;
            yield return new WaitForSeconds(61);
        }
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // --- THÊM: Tìm script PlayerStats của người chơi ---
            PlayerStats stats = collision.GetComponent<PlayerStats>();
            if (stats == null) stats = collision.GetComponentInParent<PlayerStats>();

            if (stats != null) // Nếu tìm thấy người chơi thì mới làm tiếp
            {
                openTreasue.SetActive(true);
                closeTreasue.SetActive(false);
                AudioManager.Instance.PlayTreasureSound();

                int value = Random.Range(1, 3);
                switch (value)
                {
                    case 1:
                        uiCollectHp.SetActive(true);
                        // --- THÊM: Gọi hàm hồi máu (tối đa 100) ---
                        stats.AddHP(10);
                        UnityEngine.Debug.Log("Đã hồi 10 HP!");
                        break;

                    case 2:
                        uiCollectDame.SetActive(true);
                        // --- THÊM: Gọi Coroutine tăng Dame trong 5 giây ---
                        // Lưu ý: Bạn phải thêm hàm BuffDamage vào PlayerStats mới gọi được dòng này
                        StartCoroutine(stats.BuffDamage(10, 5f));
                        UnityEngine.Debug.Log("Đã tăng 10 Dame trong 5 giây!");
                        break;
                }
                StartCoroutine(OffUICollect());
            }
        }
    }

    public IEnumerator OffUICollect()
    {
        yield return new WaitForSeconds(3);
        uiCollectCoin.SetActive(false);
        uiCollectDame.SetActive(false);
        uiCollectHp.SetActive(false);
        treasuleModel.SetActive(false);
        state.isActive = false;

        openTreasue.SetActive(false); 
        closeTreasue.SetActive(true);
    }
}
