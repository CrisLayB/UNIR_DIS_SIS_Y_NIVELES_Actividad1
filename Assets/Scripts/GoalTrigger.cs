using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class GoalTrigger : MonoBehaviour
{
    [SerializeField] private string sceneToLoad;
    [SerializeField] private UnityEvent onGoalUI;
    [SerializeField] private bool loadSceneByDefault = false;

    private void Start()
    {
        if (loadSceneByDefault)
        {
            StartCoroutine(GoalReached());
        }
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerController player = collision.GetComponent<PlayerController>();
        if (player != null)
        {
            StartCoroutine(GoalReached());
        }
    }

    private IEnumerator GoalReached()
    {
        onGoalUI?.Invoke();
        yield return new WaitForSeconds(4f);
        SceneManager.LoadScene(sceneToLoad);
    }
}
