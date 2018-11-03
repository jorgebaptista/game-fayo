using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyScript : MonoBehaviour
{
    [SerializeField]
    private GameObject projectilePrefab;

    [SerializeField]
    private Transform shootPoint;

    public void TakeDamage(float damage)
    {
        gameObject.SetActive(false);
    }

    private IEnumerator Shoot()
    {
        while (true)
        {
            GameObject projectile = Instantiate(projectilePrefab, shootPoint.transform);

            projectile.GetComponent<Rigidbody2D>().velocity = new Vector2(200f * Time.deltaTime, 0);

            yield return new WaitForSeconds(3f);
        }
    }

    private void Start()
    {
        StartCoroutine(Shoot());
    }
}
