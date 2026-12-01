using UnityEngine;

public abstract class  NPCbase : MonoBehaviour
{
    public NPCtype _type {  get; private set; }
    public NPCname _name { get; private set; }

    public virtual void Initialize(NPCstats stats)
    {
        _type = stats.Type;
        _name = stats.Name;


    }
    protected abstract void OnTickAI(float dt);
    protected abstract void OnTickPhysics(float dt);
    protected abstract void OnTickAnim(float dt);
    private void Update()
    {
        OnTickAI(Time.deltaTime);
    }
    private void FixedUpdate()
    {
        OnTickPhysics(Time.fixedDeltaTime);
    }
    private void LateUpdate()
    {
        OnTickAnim(Time.deltaTime);  
    }


}
