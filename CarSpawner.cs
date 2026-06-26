using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class CarSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject[] carPrefabs;          // array prefab mobil NPC
    public Transform[] spawnPoints;          // titik-titik spawn
    public int maxCarsInScene = 10;          // max mobil sekaligus
    public float spawnInterval = 5f;         // interval spawn dalam detik
    public float minSpawnDistance = 8f;      // jarak min dari player sebelum spawn

    [Header("References")]
    public Transform playerTransform;        // untuk cek jarak

    private List<GameObject> activeCars = new List<GameObject>();
    private float spawnTimer = 0f;

    private void Start()
    {
        // Auto find player kalau belum di-assign
        if (playerTransform == null)
        {
            GameObject player = GameObject.FindWithTag("Player");
            if (player != null) playerTransform = player.transform;
        }

        // Spawn awal langsung tanpa tunggu timer
        SpawnInitialCars();
    }

    private void Update()
    {
        // Bersihkan list dari mobil yang sudah di-destroy
        activeCars.RemoveAll(car => car == null);

        // Spawn timer
        spawnTimer += Time.deltaTime;
        if (spawnTimer >= spawnInterval)
        {
            spawnTimer = 0f;
            TrySpawn();
        }
    }

    private void SpawnInitialCars()
    {
        // Spawn 1 mobil per spawn point di awal
        foreach (var sp in spawnPoints)
        {
            if (activeCars.Count >= maxCarsInScene) break;
            SpawnAt(sp);
        }
    }

    private void TrySpawn()
    {
        if (activeCars.Count >= maxCarsInScene) return;

        // Cari spawn point yang valid (jauh dari player)
        List<Transform> validPoints = new List<Transform>();

        foreach (var sp in spawnPoints)
        {
            if (playerTransform == null)
            {
                validPoints.Add(sp);
                continue;
            }

            float distToPlayer = Vector3.Distance(
                sp.position, playerTransform.position);

            if (distToPlayer >= minSpawnDistance)
                validPoints.Add(sp);
        }

        if (validPoints.Count == 0)
        {
            Debug.Log("No valid spawn point found (all too close to player)");
            return;
        }

        // Pilih spawn point random
        Transform chosenPoint = validPoints[Random.Range(0, validPoints.Count)];
        SpawnAt(chosenPoint);
    }

    private void SpawnAt(Transform spawnPoint)
    {
        if (carPrefabs.Length == 0) return;

        // Pilih prefab random
        GameObject prefab = carPrefabs[Random.Range(0, carPrefabs.Length)];

        GameObject newCar = Instantiate(prefab, 
            spawnPoint.position, spawnPoint.rotation);

        activeCars.Add(newCar);

        // Debug.Log($"Spawned {prefab.name} at {spawnPoint.name}. " +
        //           $"Total active: {activeCars.Count}");
    }

    // Visualize spawn points di scene view
    private void OnDrawGizmos()
    {
        if (spawnPoints == null) return;

        foreach (var sp in spawnPoints)
        {
            if (sp == null) continue;
            Gizmos.color = Color.magenta;
            Gizmos.DrawWireSphere(sp.position, 1f);
            Gizmos.DrawLine(sp.position, 
                sp.position + sp.forward * 2f); // arah spawn
        }
    }
}