using System.Collections.Generic;
using UnityEngine;

public class Exploder : MonoBehaviour
{
    [SerializeField] private CubeSpawner _spawner;
    [SerializeField] private InputReader _inputReader;
    [SerializeField] private float _explosionForce = 5000f;
    [SerializeField] private float _explosionRadius = 10f;

    public event System.Action<System.Action<List<GameObject>>> OnExplode;

    private void OnEnable()
    {
        _inputReader.Clicked += HandleClick;
    }

    private void OnDisable()
    {
        _inputReader.Clicked -= HandleClick;
    }

    private void HandleClick()
    {
        OnExplode?.Invoke(Explode);

        Destroy(gameObject);
    }

    private void Explode(List<GameObject> objects)
    {
        if (objects != null)
        {
            foreach (GameObject gameObject in objects)
            {
                gameObject.GetComponent<Rigidbody>().AddExplosionForce(_explosionForce, transform.position, _explosionRadius);
            }
        }
    }
}