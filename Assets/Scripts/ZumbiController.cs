using UnityEngine;

public class ZumbiController : MonoBehaviour
{
    public float velocidade = 1.5f;
    public int vida = 50;
    public int danoAtaque = 10;
    public int pontosAoMorrer = 100;
    public float distanciaDeteccao = 6f;
    public float intervaloAtaque = 1.2f;
    public bool fazParteDaHordaFinal = false;

    private Transform player;
    private Rigidbody2D rb;
    private float proximoAtaque;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        GameObject objPlayer = GameObject.FindGameObjectWithTag("Player");
        if (objPlayer != null) player = objPlayer.transform;
    }

    void FixedUpdate()
    {
        if (player == null) return;
        float distancia = Vector2.Distance(transform.position, player.position);

        // Persegue continuamente, parando apenas na distância exata de encostar (0.35f) para não empurrar o player
        if (distancia <= distanciaDeteccao && distancia > 0.20f)
        {
            Vector2 direcao = (player.position - transform.position).normalized;
            rb.MovePosition(rb.position + direcao * velocidade * Time.fixedDeltaTime);
        }
    }

    void OnCollisionStay2D(Collision2D colisao)
    {
        if (colisao.gameObject.CompareTag("Player") && Time.time >= proximoAtaque)
        {
            proximoAtaque = Time.time + intervaloAtaque;
            PlayerController pc = colisao.gameObject.GetComponent<PlayerController>();
            if (pc != null) pc.ReceberDano(danoAtaque);
        }
    }

    public void ReceberDano(int dano)
    {
        vida -= dano;
        if (vida <= 0)
        {
            if (GameManager.instance != null)
            {
                GameManager.instance.AdicionarPontos(pontosAoMorrer);
                if (fazParteDaHordaFinal) GameManager.instance.InimigoHordaDerrotado();
            }
            Destroy(gameObject);
        }
    }
}
