using TMPro;
using UnityEngine;
public interface IInterator
{
    public string Prompt { get; }
    public void Interact(GameObject who);
}
public class PlayerInterator : MonoBehaviour
{
    public Camera camera;
    public float maxDistance;
    public LayerMask interactMask;
    public IInterator current;
    public TextMeshProUGUI hint;
    void Update()
    {
        current = Probe();
        if (current != null)
        {
            hint.text = current.Prompt;
        }
        else
        {
            hint.text = "";
        }
        if (current != null && Input.GetKeyDown(KeyCode.E))
        {
            current.Interact(gameObject);
        }
    }
    public IInterator Probe()
    {
        Ray ray = camera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance, interactMask))
        {
            return hit.collider.GetComponentInParent<IInterator>();
        }
        return null;
    }
}
