using UnityEngine;

public static class SaveDataClearer
{
    // Attribute này đảm bảo hàm sẽ được gọi tự động mỗi khi game chuẩn bị load scene đầu tiên.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void ClearSaveData()
    {
        //Debug.Log("Clearing all PlayerPrefs for a fresh start.");
        //PlayerPrefs.DeleteAll();
        //PlayerPrefs.Save();
        
        // Gợi ý: Khi bạn muốn giữ lại save, chỉ cần comment dòng DeleteAll() phía trên lại.
    }
}
