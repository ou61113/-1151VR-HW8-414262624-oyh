using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class ClearScene : MonoBehaviour
{
    public Transform picture;
    Vector3 home;
    void Awake() { home = picture.localPosition; }
    void Update()
    {
        picture.localPosition = home + Vector3.up * (0.062f * Mathf.Sin(Time.timeSinceLevelLoad * 2.5f));
        if (GameKeys.Confirm) SceneManager.LoadScene("GameScene");
    }
}
