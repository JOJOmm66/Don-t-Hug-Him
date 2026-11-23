using UnityEngine;

public class FlashLight : MonoBehaviour,IInterator
{
    public string Prompt => "按E拾取手电筒";
    public void Interact(GameObject who)
    {
        who.GetComponent<PlayerControlFlashLight>().PickFlashLight(gameObject);
    }
}
