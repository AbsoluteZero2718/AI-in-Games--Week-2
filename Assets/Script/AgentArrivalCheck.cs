using UnityEngine;
using UnityEngine.AI;

public class AgentArrivalCheck : MonoBehaviour
{
    private NavMeshAgent agent;
    public Transform destination;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    // Update is called once per frame
    void Update()
    {
        agent.SetDestination(destination.position);

        if(hasReachedDestination(agent))
        {
            Debug.Log("Agent has reached its destination.");
        }
    }

    bool hasReachedDestination(NavMeshAgent _agent)
    {
        if (_agent.remainingDistance > agent.stoppingDistance) //distance
        
            return false;
        

        if(_agent.pathPending) //if AI is waiting for a path 
        
            return false;
        

        if(_agent.hasPath && agent.velocity.sqrMagnitude > 0) //if AI has a path
        
            return false;
        

        return true;
    }
}
