using Unity.VisualScripting;
using UnityEngine;

public class TargetNearest : MonoBehaviour
{
    [SerializeField] public GameObject Nearest;
    [SerializeField] float radius = 3f;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        Nearest = FindTarget();
    }

    public GameObject FindTarget()
    {
        Collider2D NearestEnemy = null;
        Collider2D[] Enemys = Physics2D.OverlapCircleAll(transform.position,radius);
        if (Enemys.Length == 0)
            return null;
        NearestEnemy = Enemys[0];
        float Distance = Vector3.Distance(transform.position, Enemys[0].transform.position);
        foreach (Collider2D enemy in Enemys)
        {
            if (Distance > Vector3.Distance(transform.position, enemy.transform.position))
            {
                NearestEnemy = enemy;
                Distance = Vector3.Distance(transform.position, enemy.transform.position);
            }
            
        }
        return NearestEnemy.gameObject;
    }

}
