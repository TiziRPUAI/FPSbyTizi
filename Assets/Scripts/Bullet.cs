using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Bullet : MonoBehaviour
{
  private void OnCollisionEnter(Collision objetWeHit)
  {
        if (objetWeHit.gameObject.CompareTag("Target"))
        {
            print("hit " + objetWeHit.gameObject.name + " !");
            CreateBulletImpactEffect(objetWeHit);
            Destroy(gameObject);
        }
        if (objetWeHit.gameObject.CompareTag("Wall"))
        {
            print("hit a wall");
            CreateBulletImpactEffect(objetWeHit);
            Destroy(gameObject);
        }
        if (objetWeHit.gameObject.CompareTag("Beer"))
        {
            print("hit a beer bottle");
            objetWeHit.gameObject.GetComponent<BeerBottle>().Shatter();
        }


    }

    void CreateBulletImpactEffect(Collision objetWeHit)
    {
      ContactPoint contact = objetWeHit.contacts[0];

      GameObject hole = Instantiate(
          GlobalReferences.Instance.bulletImpactEffectPrefab,
            contact.point,
            Quaternion.LookRotation(contact.normal)
        );
        hole.transform.SetParent(objetWeHit.gameObject.transform);
    }
}
