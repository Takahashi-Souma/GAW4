using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneChangeWithSE : MonoBehaviour
{
    public AudioSource audioSource; // SEを再生するAudioSource
    public string nextSceneName;    // 切り替えるシーン名
    public Button button;           // UIボタン

    void Start()
    {
        button.onClick.AddListener(OnButtonClicked);
    }

    void OnButtonClicked()
    {
        // SEを再生
        audioSource.Play();

        // コルーチンでSE終了を待ってからシーン切り替え
        StartCoroutine(WaitForSEAndChangeScene());
    }

    System.Collections.IEnumerator WaitForSEAndChangeScene()
    {
        // SEが再生中なら待機
        while (audioSource.isPlaying)
        {
            yield return null;
        }

        // シーン切り替え
        SceneManager.LoadScene(nextSceneName);
    }
}

