using UnityEngine;

public class Enemy : NPCbase
{
    protected override void OnTickAI(float dt)
    {
        FindPlayer();
    }
    protected override void OnTickPhysics(float dt)
    {
        _NPCmover.MoveTo();
    }
    protected override void OnTickAnim(float dt)
    {

    }
    private void FindPlayer()
    {
        Collider[] hit = Physics.OverlapSphere(transform.position,5f);
        foreach(Collider col in hit)
        {
            if(col.gameObject.TryGetComponent<PlayerCont>(out PlayerCont cont))
            {
                _NPCmover.GetDestinationPoint(cont.transform);
            }
            else
            {
                _NPCmover.GetDestinationPoint(null);
            }
        }
    }

}
