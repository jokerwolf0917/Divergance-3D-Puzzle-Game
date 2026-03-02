using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;


public enum EnemyStates { GUARD, PATROL, CHASE ,DEAD}



[RequireComponent(typeof(NavMeshAgent))]
public class enemycontroller : MonoBehaviour
{
    
    private EnemyStates enemyStates;
    private NavMeshAgent agent;

    private Animator anim;

    [Header("Basic Settings")]
    
    public float sightRadius;

    public bool isGuard;

    private float speed;

    private GameObject attackTarget;

    public float lookAtTime;
    private float remainLookAtTime; 

    [Header("Patrol State")]
    public float patrolRange;
    private Vector3 wayPoint;
    private Vector3 guardPos;


    bool isWalk;

    bool isChase;

    bool isFollow;
    

    void Awake()
    {
        agent=GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();
        speed=agent.speed;
        guardPos = transform.position;
        remainLookAtTime = lookAtTime;
    }

    void Start()
   {
      if(isGuard)
      {
         enemyStates = EnemyStates.GUARD;
      }
      else
      {
         enemyStates = EnemyStates.PATROL;
         GetNewWayPoint();
      }
      //场景切换后修改掉
      
   }




    void Update()
    {
        SwitchStates();
        SwitchAnimation();
    }

    void SwitchAnimation()
    {
        anim.SetBool("Walk",isWalk);
        anim.SetBool("Chase",isChase);
        anim.SetBool("Follow",isFollow);

    }

    void SwitchStates()
    {
        if(FoundPlayer())
        {
            enemyStates = EnemyStates.CHASE;
            
        }

        switch (enemyStates)
        {
            case EnemyStates.GUARD:
                break;
            case EnemyStates.PATROL:
                isChase = false;
                agent.speed = speed * 0.5f;

            //判断是否到了随机巡逻点
                if (Vector3.Distance(wayPoint, transform.position) <= agent.stoppingDistance)
                {
                    isWalk = false;
                    if(remainLookAtTime>0)
                        remainLookAtTime -= Time.deltaTime;
                    else
                    GetNewWayPoint();
                }
                else
                {
                    isWalk = true;
                    agent.destination = wayPoint;
                }   

                break;
                
            case EnemyStates.CHASE:

                isWalk = false;
                isChase = true;


                agent.speed=speed;
                if(!FoundPlayer())
                {
                    isFollow = false;
                    if(remainLookAtTime>0)
                    {
                        agent.destination = transform.position;
                        remainLookAtTime -= Time.deltaTime;
                    }
               
                    else if(isGuard)
                        enemyStates = EnemyStates.GUARD;
                    else
                        enemyStates = EnemyStates.PATROL;
                }
                else
                {
                    isFollow = true;
                    agent.destination = attackTarget.transform.position;
                }
                break;
            case EnemyStates.DEAD:
                break;
        
        }
        
    }

    void GetNewWayPoint()
   {
      remainLookAtTime = lookAtTime;

      float randomX = Random.Range(-patrolRange, patrolRange);
      float randomZ = Random.Range(-patrolRange, patrolRange);

      Vector3 randomPoint = new Vector3(guardPos.x + randomX,transform.position.y, guardPos.z + randomZ);
      
      NavMeshHit hit;
      wayPoint = NavMesh.SamplePosition(randomPoint,out hit,patrolRange,1)? hit.position : transform.position;
   }

    bool FoundPlayer()
    {
        var colliders = Physics.OverlapSphere(transform.position, sightRadius);

        foreach (var target in colliders)
        {
            if (target.CompareTag("Player"))
            {
                attackTarget = target.gameObject;
                return true;
            }
        }
        attackTarget = null;
        return false;
    }

    void OnDrawGizmosSelected()
   {
      Gizmos.color = Color.blue;
      Gizmos.DrawWireSphere(transform.position,sightRadius);
   }
    
}
