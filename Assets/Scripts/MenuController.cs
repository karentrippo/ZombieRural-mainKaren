using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    public void EscolherCapita()
    {
        PlayerPrefs.SetInt("PersonagemEscolhido", 0);
        SceneManager.LoadScene("MainScene");
    }

    public void EscolherCapitao()
    {
        PlayerPrefs.SetInt("PersonagemEscolhido", 1);
        SceneManager.LoadScene("MainScene");
    }
}
