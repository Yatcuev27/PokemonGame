using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneDetails : MonoBehaviour
{
    [SerializeField] List<SceneDetails> connectedScenes;
    [SerializeField] AudioClip sceneMusic;

    public bool Isloaded { get; private set; }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            Debug.Log($"Entered {gameObject.name}");

            LoadScene();

            // GameController.Instance.SetCurrentScene(this);

            AudioManager.i.PlayMusic(sceneMusic);

            foreach (var scene in connectedScenes)
            {
                scene.LoadScene();
            }
        }
    }

    public void LoadScene()
    {
        if (!Isloaded)
        {
            StartCoroutine(LoadSceneAsync());
        }
    }

    IEnumerator LoadSceneAsync()
    {
        if (SceneManager.GetSceneByName(gameObject.name).isLoaded)
            yield break;

        var op = SceneManager.LoadSceneAsync(gameObject.name, LoadSceneMode.Additive);

        while (!op.isDone)
        {
            yield return null;
        }

        Isloaded = true;
    }
}
