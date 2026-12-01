using UnityEngine;

public class NPCinteractor : BaseInteractable
{
    [SerializeField] private NPCbase main;
    protected override void OnInteract(GameObject gameObject)
    {
        base.OnInteract(gameObject);
        Debug.Log($"{main._name}: Shut Up");
    }
}
