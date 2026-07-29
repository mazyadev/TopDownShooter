using UnityEngine;

public class hpbar : MonoBehaviour
{
    ITakeDamage takedamager;
    float full;
    GameObject fullGO;

    void Start()
    {
        takedamager = GetComponentInParent<ITakeDamage>();
        if (takedamager == null) Destroy(gameObject);
        fullGO = transform.Find("Bar").gameObject;

        takedamager.TakeDamageAction += ChangeUI;
        full = takedamager.hp;
    }

    private void ChangeUI()
    {
        fullGO.transform.localScale = new Vector3(Mathf.Clamp(takedamager.hp / full,0,1), fullGO.transform.localScale.y, fullGO.transform.localScale.z);
    }


}
