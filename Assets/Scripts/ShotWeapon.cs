using UnityEngine;

public class ShotWeapon : MonoBehaviour
{
    [SerializeField] float BulletSpeed = 0.5f;
    [SerializeField] GameObject Bullet;
    GameObject TargetEnemy;
    TargetNearest a;
    void Start()
    {
        TargetEnemy = a.GetComponent<TargetNearest>().FindTarget();
    }

    void Update()
    {

    }

    void FireBullet()
    {
        GameObject Shoot = Instantiate(Bullet, transform.position, transform.rotation);
        
        Shoot.GetComponent<Rigidbody2D>().AddForce
    }
}
