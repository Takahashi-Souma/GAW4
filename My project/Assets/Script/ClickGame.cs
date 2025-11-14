using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ClickGame : MonoBehaviour
{
    public TMP_Text timeText;
    public TMP_Text scoreText;
    public TMP_Text startText; // Ready/Go表示用
    public float gameTime = 10f;

    public CanvasGroup panelCanvasGroup; // ゲームオーバーパネル用
    public GameObject gameOverPanel;

    public CanvasGroup darkOverlay; // 背景を暗くするオーバーレイ用
    public Button retryButton; // リトライボタン

    private int clickCount = 0;
    private float remainingTime;
    private bool isPlaying = false; // 最初はfalseにしてReady演出後にtrue


    // ▼ 画像切り替え用
    public Image targetImage;         // 切り替えるUI Image
    public Sprite[] sprites;          // 切り替え用の画像リスト
    private int currentIndex = 0;


    void Start()
    {
        remainingTime = gameTime;
        scoreText.text = "Score 0";

        gameOverPanel.SetActive(false);
        panelCanvasGroup.alpha = 0f;
        darkOverlay.alpha = 0f;

        retryButton.onClick.AddListener(RetryGame);

        startText.gameObject.SetActive(true);
        StartCoroutine(StartReadySequence());

        // ▼ Imageを非表示にする
        if (targetImage != null)
        {
            targetImage.enabled = false;
        }
    }


    IEnumerator StartReadySequence()
    {
        startText.text = "Ready";
        yield return new WaitForSeconds(1f);

        startText.text = "Go!";
        yield return new WaitForSeconds(1f);

        startText.gameObject.SetActive(false);

        isPlaying = true; // ゲーム開始

        // ▼ ゲーム開始時にImageを表示
        if (targetImage != null)
        {
            targetImage.enabled = true;
        }
    }


    void Update()
    {
        if (isPlaying)
        {
            remainingTime -= Time.deltaTime;
            timeText.text = " " + Mathf.Ceil(remainingTime);

            if (Input.GetMouseButtonDown(0))
            {
                clickCount++;
                scoreText.text = "Score " + clickCount+"m";

                // ▼ 最初のクリックでImageを表示
                if (!targetImage.enabled)
                {
                    targetImage.enabled = true;
                }

                // ▼ 画像切り替え処理
                currentIndex++;
                if (currentIndex >= sprites.Length)
                {
                    currentIndex = 0;
                }
                targetImage.sprite = sprites[currentIndex];
            }

            if (remainingTime <= 0)
            {
                isPlaying = false;
                timeText.text = "Time: 0";
                timeText.gameObject.SetActive(false);
                EndGame();
            }
        }
    }


    void EndGame()
    {
        gameOverPanel.SetActive(true);
        StartCoroutine(DarkenAndShowPanel());
    }

    IEnumerator DarkenAndShowPanel()
    {
        float duration = 0.5f;
        float time = 0f;
        float targetAlpha = 2f; // 少し暗く

        while (time < duration)
        {
            time += Time.deltaTime;
            darkOverlay.alpha = Mathf.Lerp(0f, targetAlpha, time / duration);
            yield return null;
        }

        time = 0f;
        while (time < duration)
        {
            time += Time.deltaTime;
            panelCanvasGroup.alpha = Mathf.Lerp(0f, 1f, time / duration);
            yield return null;
        }

        scoreText.text = "Score" + clickCount+"m";
        Debug.Log("Game Over! Score: " + clickCount);
    }

    void RetryGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}