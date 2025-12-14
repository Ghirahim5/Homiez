using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

public class Gun : MonoBehaviour
{
    [SerializeField] private float Damage = 1f;
    [SerializeField] private float Range = 1f;
    [SerializeField] private PlayerInputHandler Input;
    [SerializeField] private Camera Cam;
    void Update()
    {
        if(Input.ShootTriggered)
        {
            Shoot();
        }
        
    }
    private void Shoot()
    {
        RaycastHit hit;
        int mask = LayerMask.GetMask("Enemy");
        if (Physics.Raycast(Cam.transform.position, Cam.transform.forward, out hit, Range, mask))
        {
            EnemyAI enemy = hit.transform.GetComponentInParent<EnemyAI>();
            if (enemy != null)
            {
                enemy.OnHit(hit);
            }
        }
        
    }
}