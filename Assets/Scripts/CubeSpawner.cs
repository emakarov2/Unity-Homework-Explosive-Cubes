using System.Collections.Generic;
using UnityEngine;

public class CubeSpawner : MonoBehaviour
{
    [SerializeField] private Exploder _exploder;
    [SerializeField] private GameObject _cubePrefab;
    [SerializeField] private float _spawnChance = 1f;
    [SerializeField] private float _spawnChanceDecrease = 2f;
    [SerializeField] private float _spawnRadius = 5f;
    [SerializeField] private float _spawnedObjectSizeDecrease = 2f;
    [SerializeField] private int _minSpawnCount = 2;
    [SerializeField] private int _maxSpawnCount = 6;

    private void OnEnable()
    {
        _exploder.OnExplode += HandleExplosion;
    }

    private void OnDisable()
    {
        _exploder.OnExplode -= HandleExplosion;
    }

    public void DecreaseSpawnChande()
    {
        _spawnChance /= _spawnChanceDecrease;
    }

    private void HandleExplosion(System.Action<List<GameObject>> callback)
    {
        List<GameObject> newCubes = null;

        if (UnityEngine.Random.value < _spawnChance)
        {
            newCubes = SpawnCubesGroup();
        }

        callback?.Invoke(newCubes);
    }

    private List<GameObject> SpawnCubesGroup()
    {
        List<GameObject> newCubes = new List<GameObject>();

        int spawnCount = UnityEngine.Random.Range(_minSpawnCount, _maxSpawnCount + 1);

        for (int i = 0; i < spawnCount; i++)
        {
            GameObject newCube = SpawnOneCube();

            newCubes.Add(newCube);
        }

        return newCubes;
    }

    private GameObject SpawnOneCube()
    {
        Vector3 spawnPosition = GetSpawnPosition();

        GameObject newCube = Instantiate(_cubePrefab, spawnPosition, Quaternion.identity);

        newCube.transform.localScale = transform.localScale / _spawnedObjectSizeDecrease;

        newCube.GetComponent<CubeSpawner>().DecreaseSpawnChande();
        
        SetRandomColor(newCube);
        
        return newCube;
    }

    private Vector3 GetSpawnPosition()
    {
        Vector3 position = UnityEngine.Random.onUnitSphere * _spawnRadius;

        position.y = Mathf.Abs(position.y);

        return transform.position + position;
    }

    private void SetRandomColor(GameObject cube)
    {
        cube.GetComponent<Renderer>().material = new Material(cube.GetComponent<Renderer>().material);

        cube.GetComponent<Renderer>().material.color = UnityEngine.Random.ColorHSV();
    }
}