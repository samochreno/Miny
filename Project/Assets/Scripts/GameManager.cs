using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GridLayoutGroup grid;
    [SerializeField] private GridLayoutGroup _grid;
    public static new AudioManager audio;

    private void Awake()
    {
        grid = _grid;

        RefreshRes();
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.F11))
        {
            if(PlayerPrefs.GetInt("FullscreenSave") == 0)
            {
                PlayerPrefs.SetInt("FullscreenSave", 1);
            }
            else if(PlayerPrefs.GetInt("FullscreenSave") == 1)
            {
                PlayerPrefs.SetInt("FullscreenSave", 0);
            }

            RefreshRes();
        }
    }

    private void RefreshRes()
    {
        if(PlayerPrefs.GetInt("FullscreenSave") == 0)
        {
            Screen.SetResolution(Screen.currentResolution.height / 3 * 4, Screen.currentResolution.height, true);
        }
        else if(PlayerPrefs.GetInt("FullscreenSave") == 1)
        {
            Screen.SetResolution(Screen.currentResolution.height / 3 * 4 / 2, Screen.currentResolution.height / 2, false);
        }
    }
}
