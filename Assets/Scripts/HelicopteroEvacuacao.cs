using UnityEngine;

public class HelicopteroEvacuacao : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D outro)
    {
        if (outro.CompareTag("Player") && GameManager.instance != null)
        {
            if (GameManager.instance.inimigosHordaRestantes <= 0)
            {
                GameManager.instance.FinalizarJogo(true);
            }
        }
    }
}
