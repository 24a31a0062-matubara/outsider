using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CreditRoll : MonoBehaviour
{
    [SerializeField] private RectTransform creditText;
    [SerializeField] private Image whiteFade;

    [SerializeField] private float scrollSpeed = 50f;
    [SerializeField] private float fadeDuration = 2f;

    private float startY = -1600f;
    private float endY = 1600f;

    private void Start()
    {
        creditText.anchoredPosition = new Vector2(
            creditText.anchoredPosition.x,
            startY
        );

        Color color = whiteFade.color;
        color.a = 0f;
        whiteFade.color = color;
    }

    private void Update()
    {
        creditText.anchoredPosition +=
            Vector2.up * scrollSpeed * Time.deltaTime;

        if (creditText.anchoredPosition.y >= endY)
        {
            enabled = false;
            StartCoroutine(EndCredits());
        }
    }

    private IEnumerator EndCredits()
    {
        yield return new WaitForSeconds(1f);

        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            Color color = whiteFade.color;
            color.a = Mathf.Clamp01(elapsed / fadeDuration);
            whiteFade.color = color;

            yield return null;
        }

        SceneManager.LoadScene("TitleScene");
    }
}