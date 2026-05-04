using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gunner : MonoBehaviour
{
    public Transform player; 
    [SerializeField] GameObject fastBulletPrefab;
    [SerializeField] Transform firePoint;

    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float offScreenX = 2.5f; 
    [SerializeField] float onScreenX = 1.5f;
    void Start()
    {
        StartCoroutine(AttackCycle());
    }

    IEnumerator AttackCycle()
    {
        while (true)
        {
            if (player != null)
            {
                transform.position = new Vector3(offScreenX, player.position.y, transform.position.z);
            }

            Vector3 targetPos = new Vector3(onScreenX, transform.position.y, transform.position.z);
            while (Vector3.Distance(transform.position, targetPos) > 0.01f)
            {
                transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);
                yield return null;
            }

            if (player != null)
            {
                for (int i = 0; i < 3; i++)
                {
                    Instantiate(fastBulletPrefab, firePoint.position, Quaternion.identity);
                    yield return new WaitForSeconds(0.5f);
                }
            }

            yield return new WaitForSeconds(2f);

            targetPos = new Vector3(offScreenX, transform.position.y, transform.position.z);
            while (Vector3.Distance(transform.position, targetPos) > 0.01f)
            {
                transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);
                yield return null;
            }

            yield return new WaitForSeconds(3f);
        }
    }

    void Dead()
    {
        Destroy(gameObject);
    }
}
