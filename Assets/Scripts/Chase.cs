using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(CharacterController))]
public class Chase : MonoBehaviour
{
    public Transform target;
    public float speed = 8f;
    public float catchDistance = 1f;
    public string loseSceneName = "Lose";

    CharacterController cc;

    void Awake()
    {
        cc = GetComponent<CharacterController>();
    }

    void Start()
    {
        var go = GameObject.FindWithTag("Player");
        if (go != null) target = go.transform;
        else Debug.LogError("No object with tag 'Player' found.");
    }

    void Update()
    {
        if (target == null) return;

        // direction toward player on the XZ plane
        Vector3 dir = target.position - transform.position;
        dir.y = 0f;
        float dist = dir.magnitude;

        if (dist > catchDistance)
        {
            // this will automatically collide/slide against colliders
            cc.Move(dir.normalized * speed * Time.deltaTime);

            // also rotate to face
            if (dir.sqrMagnitude > 0.001f)
                transform.forward = dir.normalized;
        }
        else
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(loseSceneName);
        }
    }
}
