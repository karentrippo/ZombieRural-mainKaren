using UnityEngine;

public class ItemColetavel : MonoBehaviour
{
    public enum TipoItem { Municao, KitMedico }
    public TipoItem tipo;
    public int valor = 15;

    void OnTriggerEnter2D(Collider2D outro)
    {
        if (outro.CompareTag("Player"))
        {
            PlayerController player = outro.GetComponent<PlayerController>();
            if (player != null)
            {
                if (tipo == TipoItem.Municao) player.AdicionarMunicao(valor);
                else player.Curar(valor);
            }
            Destroy(gameObject);
        }
    }
}
