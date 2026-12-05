using UnityEngine;
using System.Collections;

public class Bus : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 3f;
    public float targetZ = 2899f;

    private bool isMoving = false;

    public void SpawnBus()
    {
        gameObject.SetActive(true);
        Debug.Log("BUS SPAWNED");
        StartCoroutine(MoveBus());
    }

    IEnumerator MoveBus()
    {
        isMoving = true;
        Debug.Log("BUS MOVING");

        while (transform.position.z > targetZ)
        {
            Vector3 targetPosition = new Vector3(
                transform.position.x,
                transform.position.y,
                targetZ
            );

            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPosition,
                moveSpeed * Time.deltaTime
            );

            yield return null;
        }

        isMoving = false;
    }
}

