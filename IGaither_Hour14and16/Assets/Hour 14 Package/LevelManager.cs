using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
	public string sceneToLoad = "IGaither_Hour16";


	public void LoadGame ()
	{
		SceneManager.LoadScene(sceneToLoad);
	}
}
