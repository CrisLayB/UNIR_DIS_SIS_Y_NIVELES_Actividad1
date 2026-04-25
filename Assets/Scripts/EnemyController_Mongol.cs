using System.Collections;
using UnityEngine;

public class EnemyController_Samurai : EnemyController
{
    private bool attakingAnimation = false;
    
    private void OnCollisionStay2D(Collision2D collision)
    {
        PlayerController player = collision.gameObject.GetComponent<PlayerController>();
        if (player != null && !attakingAnimation)
        {
            player.TakeDamage(20f);
            StartCoroutine(AttackAnimation());
        }        
    }

    private IEnumerator AttackAnimation()
    {
        attakingAnimation = true;
        animator.SetTrigger("PerformAttack");
        yield return new WaitForSeconds(1f);
        attakingAnimation = false;
    }
}
