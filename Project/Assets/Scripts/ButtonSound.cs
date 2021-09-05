using UnityEngine;
using UnityEngine.UI;

public class ButtonSound : MonoBehaviour
{
    public void Hover()
    {
        if(GetComponent<Button>().enabled == true) GameManager.audio.Play("click2");
    }

    public void Click()
    {
        GameManager.audio.Play("click1");
    }
}
