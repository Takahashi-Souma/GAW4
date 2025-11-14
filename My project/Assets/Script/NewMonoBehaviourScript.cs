using UnityEngine;
using UnityEngine.SceneManagement;

public class NewMonoBehaviourScript : MonoBehaviour
{
    // ボタンが押されたときに呼ばれる関数
    public void OnButtonClick()
    {
        SceneManager.LoadScene("main"); // "NextScene" は移動先のシーン名
    }
}