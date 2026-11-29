using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class TelaFinalController : MonoBehaviour
{
    public TextMeshProUGUI textoResultado;
    public TextMeshProUGUI textoPontuacaoFinal;

    void Start()
    {
        bool venceu = PlayerPrefs.GetInt("Vitoria", 0) == 1;
        int pontos = PlayerPrefs.GetInt("PontuacaoFinal", 0);

        if (textoResultado != null)
            textoResultado.text = venceu ? "VITÓRIA! VOCÊ ESCAPOU DA CHAPADA!" : "DERROTA! VOCÊ FOI INFECTADO!";

        if (textoPontuacaoFinal != null)
            textoPontuacaoFinal.text = "Pontuação Final: " + pontos;
    }

    public void VoltarMenu()
    {
        SceneManager.LoadScene("MenuInicial");
    }
}
