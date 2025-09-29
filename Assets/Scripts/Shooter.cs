using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Shooter : MonoBehaviour
{
    [SerializeField] private GameObject _bulletPrefab;
    [SerializeField] private Transform _target;
    [SerializeField] private float _delay;
    [SerializeField] private float _bulletSpeed;

    private void Start()
    {
        StartCoroutine(BulletShooter());
    }

    private IEnumerator BulletShooter()
    {
        var delay = new WaitForSeconds(_delay);
        bool isWork = true;
        int leftMouseButton = 0;

        while (isWork)
        {
            if (Input.GetMouseButton(leftMouseButton))
            {
                Vector3 direction = (_target.position - transform.position).normalized;
                GameObject newBullet = Instantiate(_bulletPrefab, transform.position + direction, Quaternion.identity);
                Rigidbody newBulletRigidbody = newBullet.GetComponent<Rigidbody>();
                newBulletRigidbody.transform.up = direction;
                newBulletRigidbody.velocity = direction * _bulletSpeed;

                yield return delay;
            }

            yield return null;
        }
    }
}