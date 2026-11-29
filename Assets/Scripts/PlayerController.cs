using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movimentação")]
    public float speed = 3.5f;
    private Rigidbody2D rb;
    private Vector2 movementDirection;
    private Vector2 ultimaDirecao = Vector2.right;

    [Header("Vida e Munição")]
    public int vidaMax = 100;
    public int vidaAtual = 100;
    public int municaoMax = 60;
    public int municaoAtual = 30;

    [Header("Combate")]
    public GameObject prefabBala;
    public GameObject claraoRifle;
    public Transform pontoDeTiro;
    public float forcaBala = 12f;
    public GameObject efeitoFogoTiro;


    [Header("Animações dos Personagens")]
    public RuntimeAnimatorController controllerCapita;
    public RuntimeAnimatorController controllerCapitao;

    private Animator anim;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        vidaAtual = vidaMax;

        // Garante que o boneco fique sempre reto (sem rotação residual)
        transform.rotation = Quaternion.identity;

        // Carrega Capitã (0) ou Capitão (1) escolhido no Menu Inicial
        int escolha = PlayerPrefs.GetInt("PersonagemEscolhido", 0);
        if (anim != null)
        {
            if (escolha == 0 && controllerCapita != null) anim.runtimeAnimatorController = controllerCapita;
            if (escolha == 1 && controllerCapitao != null) anim.runtimeAnimatorController = controllerCapitao;
        }
    }

    void Update()
    {
        HandleMovement();

        // Atirar com Espaço ou Clique Esquerdo do Mouse
        if ((Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0)) && municaoAtual > 0)
        {
            Atirar();
        }
    }

    void FixedUpdate()
    {
        // Controla a velocidade diretamente para o personagem parar na hora ao soltar as teclas
        rb.linearVelocity = movementDirection * speed;
    }

    void HandleMovement()
    {
        float horizontal = 0f;
        float vertical = 0f;

        if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W)) vertical = 1f;
        if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S)) vertical = -1f;
        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) horizontal = 1f;
        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A)) horizontal = -1f;

        movementDirection = new Vector2(horizontal, vertical).normalized;

        if (movementDirection != Vector2.zero)
        {
            ultimaDirecao = movementDirection;
            if (pontoDeTiro != null)
            {
                pontoDeTiro.localPosition = new Vector3(ultimaDirecao.x * 0.14f, 0.09f + (ultimaDirecao.y * 0.12f), 0f);
            }


        }

        // Envia os parâmetros exatos para o Blend Tree de 8 direções no Animator
        if (anim != null)
        {
            anim.SetBool("Andando", movementDirection != Vector2.zero);
            anim.SetFloat("DirX", ultimaDirecao.x);
            anim.SetFloat("DirY", ultimaDirecao.y);
        }
    }

    void Atirar()
    {
        if (prefabBala == null) return;

        municaoAtual--;
        Vector3 posTiro = (pontoDeTiro != null) ? pontoDeTiro.position : transform.position;

        float angulo = Mathf.Atan2(ultimaDirecao.y, ultimaDirecao.x) * Mathf.Rad2Deg;
        Quaternion rotacaoTiro = Quaternion.Euler(0f, 0f, angulo);

        // Faz o clarão inicial piscar colado na ponta do rifle!
        if (claraoRifle != null)
        {
            GameObject clarao = Instantiate(claraoRifle, posTiro, rotacaoTiro, pontoDeTiro);
            Destroy(clarao, 0.08f);
        }


        // Dispara o projétil
        GameObject bala = Instantiate(prefabBala, posTiro, rotacaoTiro);
        Rigidbody2D rbBala = bala.GetComponent<Rigidbody2D>();
        rbBala.linearVelocity = ultimaDirecao * forcaBala;
        Destroy(bala, 2f);
    }



    public void ReceberDano(int dano)
    {
        vidaAtual -= dano;
        if (vidaAtual <= 0)
        {
            vidaAtual = 0;
            if (GameManager.instance != null)
                GameManager.instance.FinalizarJogo(false);
        }
    }

    public void Curar(int quantidade)
    {
        vidaAtual = Mathf.Min(vidaAtual + quantidade, vidaMax);
    }

    public void AdicionarMunicao(int quantidade)
    {
        municaoAtual = Mathf.Min(municaoAtual + quantidade, municaoMax);
    }
}
