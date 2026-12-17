using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IDamageDealer
{

    void DealDamage(GameObject target);


    int CalculateDamage(GameObject target);


    bool DestroyAfterHit { get; set; }
}
