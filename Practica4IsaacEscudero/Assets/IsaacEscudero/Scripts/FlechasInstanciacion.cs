using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class FlechasInstanciacion : MonoBehaviour
{
    [SerializeField] List<GameObject> listaFlechas = new List<GameObject>();
    public static FlechasInstanciacion instance;
    ARTrackedImageManager _aRTrackedImageManager;
    int lastIndex = 0;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(this);
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Rigidbody[] tempListaRigidBody;
        tempListaRigidBody = GetComponentsInChildren<Rigidbody>();
        _aRTrackedImageManager = FindFirstObjectByType<ARTrackedImageManager>();
        for (int i = 0; i < tempListaRigidBody.Length; i++)
        {
            listaFlechas.Add(tempListaRigidBody[i].gameObject);
        }
        for (int i = 1; i < listaFlechas.Count; i++)
        {
            listaFlechas[i].SetActive(false);
        }
    }
    private void LateUpdate()
    {
        transform.rotation = Quaternion.LookRotation(Vector3.forward, Vector3.up);
    }
    internal void GetNextIndex(int nextIndex)
    {
        if (nextIndex < listaFlechas.Count)
        {
            listaFlechas[nextIndex].SetActive(true);
        }
        listaFlechas[lastIndex].SetActive(false);
        lastIndex++;
    }
    internal int GetListCount()
    {
        return listaFlechas.Count;
    }
}
