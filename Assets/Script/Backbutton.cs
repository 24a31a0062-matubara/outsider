using UnityEngine;
using UnityEngine.SceneManagement;

public class Backbutton : MonoBehaviour
{
    [SerializeField] private GameObject saveLoadPanel;

    // ƒ^ƒCƒgƒ‹‰æ–Ê‚É–ß‚é
    public void ReturnToTitle()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("TitleScene");
    }
}