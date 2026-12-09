using UnityEngine;
using UnityEngine.AI;

public class MonsterMove : MonoBehaviour
{
    //第一版的怪物AI脚本，太底层
    //public Transform targetLocation;
    //public float moveSpeed;
    //public float stopDistance;
    //void Update()
    //{
    //    if (targetLocation == null) return;
    //    Vector3 moveDirection = targetLocation.position - transform.position;
    //    moveDirection.y = 0;
    //    float dist = moveDirection.magnitude;
    //    if (dist <=stopDistance) return;
    //    Vector3 dir = moveDirection/dist;
    //    Quaternion look = Quaternion.LookRotation(dir);
    //    this.transform.rotation = Quaternion.Slerp(transform.rotation, look, 10f * Time.deltaTime);
    //    this.transform.Translate(dir*moveSpeed*Time.deltaTime,Space.World);
    //}
    //新版怪物AI，采用NavMesh寻路，使用状态机
    public enum MonsterState
    {
        Patrol,
        Chase,
        Return
    }
    [Header("目标")]
    public Transform targetLocation;

    [Header("追击范围")]
    public float chaseRange = 7f;
    public float giveUpRange = 10f;

    [Header("巡逻")]
    public float patrolRadius = 5f;
    public float waitTime = 2f;

    private NavMeshAgent agent;
    private MonsterState state = MonsterState.Patrol;
    private Vector3 homePosition;
    private float waitTimer;
    float HorizontalDistanceTo(Vector3 worldPos)
    {
        Vector3 a = new Vector3(worldPos.x, 0f, worldPos.z);
        Vector3 b = new Vector3(transform.position.x, 0f, transform.position.z);
        return Vector3.Distance(a, b);
    }
    void DoPatrol()
    {
        
    }
    void DoChase()
    {
        
    }
    void DoReturn()
    {
        
    }
    void UpdateState(float dist)
    {
        switch (state)
        {
            case MonsterState.Patrol:
                break;
            case MonsterState.Chase:
                break;
            case MonsterState.Return:
                break;
        }
    }
        void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }
    void Start()
    {
        if (agent == null) return;
        homePosition = transform.position;
        PickRandomPoint();
    }
    void Update()
    {
        if (agent == null || targetLocation == null) return;
        float dist = HorizontalDistanceTo(targetLocation.position);
        switch (state)
        {
            case MonsterState.Patrol:
                DoPatrol();
                break;
            case MonsterState.Chase:
                DoChase();
                break;
            case MonsterState.Return:
                DoReturn();
                break;
        }
    }
    
}
