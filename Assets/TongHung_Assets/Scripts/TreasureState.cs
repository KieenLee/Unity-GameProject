using UnityEngine;

public class TreasureState : MonoBehaviour
{
    public int treasureId;
    public bool isActive;
    public Vector3 lastPosition;
    public bool isShowingPhase;
    
    public GameObject treasuleModel;
    
    [HideInInspector] public bool isLoadedFromSave = false;

    public void LoadState(TreasureData data)
    {
        isLoadedFromSave = true;
        isActive = data.isActive;
        lastPosition = new Vector3(data.posX, data.posY, 0);
        isShowingPhase = data.isShowingPhase;
        
        if (treasuleModel != null)
        {
            treasuleModel.SetActive(isActive);
            if (isActive)
            {
                treasuleModel.transform.localPosition = lastPosition;
            }
        }
    }
}
