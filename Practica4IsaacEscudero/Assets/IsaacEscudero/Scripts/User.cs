using UnityEngine;

public class User : MonoBehaviour
{
    [SerializeField] int numberLayer;
    int newIndex = 0;
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.layer == numberLayer && newIndex < FlechasInstanciacion.instance.GetListCount())
        {
            newIndex++;
            FlechasInstanciacion.instance.GetNextIndex(newIndex);
        }
    }
}
