using UnityEngine;
using System.Collections;

public class CircleModel : MonoBehaviour
{
    [SerializeField] float minTime = 1f;
    [SerializeField] float maxTime = 10f;

    private float random;

    void Awake()
    {
        random = Random.Range(minTime, maxTime);
        StartCoroutine(WaitToKill());
    }

    private IEnumerator WaitToKill()
    {
        yield return new WaitForSeconds(random);
        Destroy(gameObject);
    }
}
