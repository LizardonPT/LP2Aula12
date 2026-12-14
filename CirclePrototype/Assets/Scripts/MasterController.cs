using UnityEngine;

public class MasterController : MonoBehaviour
{
    [SerializeField]
    private GameObject circlePrefab;
    
    private View view;
    
    private void Awake()
    {
        view = GetComponent<View>();
    }

    private void OnEnable()
    {
        view.MouseClick += SpawnCircle;
    }

    private void OnDisable()
    {
        view.MouseClick -= SpawnCircle;
    }

    private void SpawnCircle(Vector2 pos)
    {
        GameObject newCircle = Instantiate(circlePrefab, transform);
        newCircle.transform.position = pos;
    }
}
