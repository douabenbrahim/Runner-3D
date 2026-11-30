using UnityEngine;

// Up arrow = run, Left/Right = change lane, Space = jump.
// Touching an obstacle sends the player back to the last checkpoint.
[RequireComponent(typeof(Animator))]
public class RunnerPlayer : MonoBehaviour
{
    public RunnerTrack track;
    public float speed = 12f;
    public float speedIncreasePerLap = 1f;
    public float maxSpeed = 30f;
    public float laneChangeSpeed = 20f;
    public float jumpHeight = 1.25f;
    public float gravity = 30f;
    public int checkpointScore = 5;
    public int lapScore = 10;
    public string runParameter = "EstCourse";
    public float runAnimationSpeed = 1.8f;

    public float Distance { get; private set; }
    public float Lateral { get; private set; }

    Animator animator;
    bool running;
    bool grounded = true;
    int lane;
    int checkpoint;
    float height;
    float verticalSpeed;

    void Start()
    {
        animator = GetComponent<Animator>();
        animator.applyRootMotion = false;
        animator.SetBool(runParameter, false);
        lane = track.laneCount / 2;
        Lateral = track.LaneOffset(lane);
        UpdatePosition();
    }

    void Update()
    {
        // lane change
        if (Input.GetKeyDown(KeyCode.LeftArrow)) lane = Mathf.Max(0, lane - 1);
        if (Input.GetKeyDown(KeyCode.RightArrow)) lane = Mathf.Min(track.laneCount - 1, lane + 1);

        // jump
        if (grounded && Input.GetKeyDown(KeyCode.Space))
        {
            grounded = false;
            verticalSpeed = Mathf.Sqrt(2f * gravity * jumpHeight);
        }

        // run animation
        bool wantsToRun = Input.GetKey(KeyCode.UpArrow);
        if (wantsToRun != running)
        {
            running = wantsToRun;
            animator.SetBool(runParameter, running);
            animator.speed = running ? runAnimationSpeed : 1f;
        }

        if (running) Run();

        Lateral = Mathf.MoveTowards(Lateral, track.LaneOffset(lane), laneChangeSpeed * Time.deltaTime);

        if (!grounded) Fall();

        UpdatePosition();
    }

    void Run()
    {
        Distance += speed * Time.deltaTime;

        // finished a lap
        if (Distance >= track.LapLength)
        {
            Distance -= track.LapLength;
            checkpoint = 0;
            speed = Mathf.Min(maxSpeed, speed + speedIncreasePerLap);
            RunnerGameManager.Instance.AddScore(lapScore);
            RunnerGameManager.Instance.ResetCoins();
            RunnerGameManager.Instance.PlayCheckpointEffect(0);
        }

        // passed a checkpoint gate
        while (checkpoint + 1 < track.checkpointCount && Distance >= track.CheckpointDistance(checkpoint + 1))
        {
            checkpoint++;
            RunnerGameManager.Instance.AddScore(checkpointScore);
            RunnerGameManager.Instance.PlayCheckpointEffect(checkpoint);
        }
    }

    void Fall()
    {
        verticalSpeed -= gravity * Time.deltaTime;
        height += verticalSpeed * Time.deltaTime;
        if (height <= 0f)
        {
            height = 0f;
            verticalSpeed = 0f;
            grounded = true;
        }
    }

    void UpdatePosition()
    {
        transform.SetPositionAndRotation(track.PointAt(Distance, Lateral, height), track.RotationAt(Distance));
    }

    void OnTriggerEnter(Collider other)
    {
        RunnerCoin coin = other.GetComponentInParent<RunnerCoin>();
        if (coin != null)
        {
            coin.Collect();
        }
        else if (other.GetComponentInParent<RunnerObstacle>() != null)
        {
            Respawn();
        }
    }

    void Respawn()
    {
        Distance = track.CheckpointDistance(checkpoint);
        lane = track.laneCount / 2;
        Lateral = track.LaneOffset(lane);
        height = 0f;
        verticalSpeed = 0f;
        grounded = true;
        UpdatePosition();
    }
}
