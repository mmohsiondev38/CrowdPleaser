using UnityEngine;
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public class Agent : MonoBehaviour
{
    public Transform target;
    public Transform agentModel;
    [SerializeField] private float moveForce = 12f;
    [SerializeField] private float bounceSpeed = 4f;
    [SerializeField] private float maxSpeed = 6f;

    private Rigidbody agentRigidbody;
    private LevelManager levelManager;
    private bool hasReachedGoal;

    void Awake()
    {
        agentRigidbody = GetComponent<Rigidbody>();
    }

    void Start()
    {
        if (target == null)
        {
            GameObject goalObject = GameObject.Find("Goal");
            if (goalObject != null)
            {
                target = goalObject.transform;
            }
        }

        levelManager = ResolveLevelManager();
    }
    void Update()
    {
        if (target == null) return;
        if (agentModel == null) return;
        agentModel.LookAt(target);
    }
    void FixedUpdate()
    {
        if (hasReachedGoal || target == null)
        {
            return;
        }

        Vector3 toTarget = target.position - transform.position;
        toTarget.y = 0f;

        if (toTarget.sqrMagnitude < 0.0001f)
        {
            return;
        }

        Vector3 moveDirection = toTarget.normalized;
        agentRigidbody.AddForce(moveDirection * moveForce, ForceMode.Force);

        Vector3 planarVelocity = new Vector3(agentRigidbody.linearVelocity.x, 0f, agentRigidbody.linearVelocity.z);
        if (planarVelocity.sqrMagnitude > maxSpeed * maxSpeed)
        {
            Vector3 clampedVelocity = planarVelocity.normalized * maxSpeed;
            agentRigidbody.linearVelocity = new Vector3(clampedVelocity.x, agentRigidbody.linearVelocity.y, clampedVelocity.z);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (hasReachedGoal || collision.contactCount == 0)
        {
            return;
        }

        if (!ShouldBounceFrom(collision.collider))
        {
            return;
        }

        Vector3 currentVelocity = agentRigidbody.linearVelocity;
        Vector3 reflectedVelocity = Vector3.Reflect(currentVelocity, collision.GetContact(0).normal);
        reflectedVelocity.y = 0f;

        if (reflectedVelocity.sqrMagnitude < 0.0001f)
        {
            reflectedVelocity = -new Vector3(currentVelocity.x, 0f, currentVelocity.z);
        }

        if (reflectedVelocity.sqrMagnitude < 0.0001f)
        {
            reflectedVelocity = -transform.forward;
            reflectedVelocity.y = 0f;
        }

        float speed = Mathf.Max(currentVelocity.magnitude, bounceSpeed);
        agentRigidbody.linearVelocity = reflectedVelocity.normalized * speed;
    }

    void OnTriggerEnter(Collider other)
    {
        if (hasReachedGoal || other.gameObject.name != "Goal")
        {
            return;
        }

        hasReachedGoal = true;
        agentRigidbody.linearVelocity = Vector3.zero;
        agentRigidbody.angularVelocity = Vector3.zero;

        LevelManager activeLevelManager = ResolveLevelManager();
        if (activeLevelManager != null)
        {
            activeLevelManager.AgentReachedGoal();
        }

        gameObject.SetActive(false);
    }

    private bool ShouldBounceFrom(Collider other)
    {
        if (other.isTrigger)
        {
            return false;
        }

        return other.gameObject.layer == 7 || other.GetComponentInParent<Agent>() != null;
    }

    private LevelManager ResolveLevelManager()
    {
        if (levelManager == null && GameManager.Instance != null)
        {
            levelManager = GameManager.Instance.LevelManager;
        }

        return levelManager;
    }
}
