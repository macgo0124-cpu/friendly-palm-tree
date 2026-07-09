using UnityEngine;

public class MagneticPickup : MonoBehaviour
{
    public Transform player;
    public float activationDistance = 8f;
    public float moveSpeed = 10f;

    void Update()
    {
        if (player == null)
            return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= activationDistance)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                player.position,
                moveSpeed * Time.deltaTime
            );
        }

        if (distance <= 0.5f)
        {
            // Aquí puedes otorgar el objeto al jugador,
            // reproducir un efecto y eliminar el objeto.
            Destroy(gameObject);
        }
    }
}
