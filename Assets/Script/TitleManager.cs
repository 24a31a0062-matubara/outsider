using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Globalization;
using TMPro;

public class TitleManager : MonoBehaviour
{
    [Header("セーブ管理")]
    [SerializeField] private SaveManager saveManager;

    [Header("設定画面")]
    [SerializeField] private GameObject settingsPanel;

    [Header("音量スライダー")]
    [SerializeField] private Slider bgmVolumeSlider;
    [SerializeField] private Slider seVolumeSlider;

    [Header("文章速度入力欄")]
    [SerializeField] private TMP_InputField textSpeedInput;

    public static SaveData PendingContinueData;

    private void Start()
    {
        bgmVolumeSlider.value = PlayerPrefs.GetFloat("BGMVolume", 1f);
        seVolumeSlider.value = PlayerPrefs.GetFloat("SEVolume", 1f);

        float speed = PlayerPrefs.GetFloat("TextSpeed", 0.05f);
        textSpeedInput.text = speed.ToString("0.00");
    }

    // NEW GAME
    public void NewGame()
    {
        PendingContinueData = null;
        SceneManager.LoadScene("GameScene");
    }

    // CONTINUE
    public void ContinueGame()
    {
        int latestSlot = saveManager.GetLatestSaveSlot();

        if (latestSlot < 0)
        {
            Debug.LogWarning("セーブデータがありません。");
            return;
        }

        PendingContinueData = saveManager.LoadFromSlot(latestSlot);

        if (PendingContinueData == null)
        {
            Debug.LogError("セーブデータの読み込みに失敗しました。");
            return;
        }

        SceneManager.LoadScene("GameScene");
    }

    // ENDING LIST
    public void OpenEndingList()
    {
        SceneManager.LoadScene("ENDScene");
    }

    // SETTINGSを開く
    public void OpenSettings()
    {
        settingsPanel.SetActive(true);
    }

    // SETTINGSを閉じる
    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
    }

    // BGM音量変更
    public void ChangeBGMVolume(float volume)
    {
        AudioManager.Instance.SetBGMVolume(volume);
    }

    // SE音量変更
    public void ChangeSEVolume(float volume)
    {
        AudioManager.Instance.SetSEVolume(volume);
    }

    // 文章速度変更
    public void ChangeTextSpeed(string value)
    {
        Debug.Log("入力された文章速度：" + value);
        if (float.TryParse(
            value,
            NumberStyles.Float,
            CultureInfo.InvariantCulture,
            out float speed))
        {
            speed = Mathf.Clamp(speed, 0.01f, 0.20f);

            PlayerPrefs.SetFloat("TextSpeed", speed);
            PlayerPrefs.Save();

            textSpeedInput.text = speed.ToString("0.00", CultureInfo.InvariantCulture);

            Debug.Log("文章速度を変更：" + speed);
        }
        else
        {
            textSpeedInput.text =
                PlayerPrefs.GetFloat("TextSpeed", 0.05f)
                .ToString("0.00", CultureInfo.InvariantCulture);
        }
    }

    // EXIT
    public void ExitGame()
    {
        Debug.Log("ゲームを終了します");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}