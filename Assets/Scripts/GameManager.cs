using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public TextMeshProUGUI textoVida;
    public TextMeshProUGUI textoMunicao;
    public TextMeshProUGUI textoPontos;
    public TextMeshProUGUI textoHorda;

    public int inimigosHordaRestantes;
    private int pontuacao = 0;
    private PlayerController player;

    void Awake() { instance = this; }

    void Start()
    {
        GameObject objPlayer = GameObject.FindGameObjectWithTag("Player");
        if (objPlayer != null) player = objPlayer.GetComponent<PlayerController>();

        ZumbiController[] todosZumbis = FindObjectsByType<ZumbiController>(FindObjectsSortMode.None);
        inimigosHordaRestantes = 0;
        foreach (var z in todosZumbis)
        {
            if (z.fazParteDaHordaFinal) inimigosHordaRestantes++;
        }
    }

    void Update()
    {
        if (player == null) return;
        if (textoVida != null) textoVida.text = "Vida: " + player.vidaAtual;
        if (textoMunicao != null) textoMunicao.text = "Munição: " + player.municaoAtual;
        if (textoPontos != null) textoPontos.text = "Pontos: " + pontuacao;
        if (textoHorda != null)
        {
            textoHorda.text = inimigosHordaRestantes > 0
                ? "Horda Final: " + inimigosHordaRestantes
                : "Helicóptero Liberado!";
        }
    }

    public void AdicionarPontos(int valor) { pontuacao += valor; }
    public void InimigoHordaDerrotado() { inimigosHordaRestantes--; }

    public void FinalizarJogo(bool vitoria)
    {
        PlayerPrefs.SetInt("PontuacaoFinal", pontuacao);
        PlayerPrefs.SetInt("Vitoria", vitoria ? 1 : 0);
        SceneManager.LoadScene("TelaFinal");
    }
}
