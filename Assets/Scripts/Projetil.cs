using UnityEngine;

public class Projetil : MonoBehaviour
{
    public int dano = 25;
    public GameObject particulaImpacto;

    void OnTriggerEnter2D(Collider2D outro)
    {
        if (outro.CompareTag("Inimigo"))
        {
            ZumbiController zumbi = outro.GetComponent<ZumbiController>();
            if (zumbi != null) zumbi.ReceberDano(dano);

            if (particulaImpacto != null)
                Instantiate(particulaImpacto, transform.position, Quaternion.identity);

            Destroy(gameObject);
        }
    }
}
