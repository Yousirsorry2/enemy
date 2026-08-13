using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WaveSpawn : MonoBehaviour
{
    [System.Serializable]
    public class Wave
    {
        public GameObject[] enemyPrefabs;
        public int enemyCount;
        public float spawnDelay = 1f;
        public GameObject[] bossPrefab;
    }

    public Wave[] waves;
    public Transform[] spawnPoints;
    public int timeBetweenWaves = 5;

    
    public Transform[] bossSpawnPoints;

    public int currentWave = 0;
    private bool isSpawning = false;

    public Text WaveCDText;

    void Start()
    {
        if (WaveCDText != null)
            WaveCDText.text = "";

        StartCoroutine(StartNextWave());
    }

    IEnumerator StartNextWave()
    {
        while (currentWave < waves.Length)
        {
            StartCoroutine(ShowTimeCd(timeBetweenWaves--, currentWave));
            yield return new WaitForSeconds(timeBetweenWaves++);

            isSpawning = true;
            Wave wave = waves[currentWave];

            Debug.Log($"Starting Wave {currentWave + 1}");

            for (int i = 0; i < wave.enemyCount; i++)
            {
                SpawnEnemy(wave);
                yield return new WaitForSeconds(wave.spawnDelay);
            }
            

            isSpawning = false;

            // Wait until all enemies are dead

            if (wave.bossPrefab != null && wave.bossPrefab.Length > 0 && bossSpawnPoints.Length > 0)
            {
                GameObject bossToSpawn = wave.bossPrefab[Random.Range(0, wave.bossPrefab.Length)];
                Transform bossSpawn = bossSpawnPoints[Random.Range(0, bossSpawnPoints.Length)];
                Instantiate(bossToSpawn, bossSpawn.position, Quaternion.identity);
            }
            yield return new WaitUntil(() =>
        GameObject.FindGameObjectsWithTag("Player").Length == 0);



            currentWave++;
        }

        if (WaveCDText != null)
            WaveCDText.text = "";

        // Optionally destroy this script or GameObject after boss spawn
        Destroy(this.gameObject);
    }

    void SpawnEnemy(Wave wave)
    {
        GameObject prefab = wave.enemyPrefabs[Random.Range(0, wave.enemyPrefabs.Length)];
        Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
        Instantiate(prefab, spawnPoint.position, Quaternion.identity);
    }

    IEnumerator ShowTimeCd(int time, int wave)
    {
        wave++;
        while (time > 0)
        {
            if (WaveCDText != null)
                WaveCDText.text = time.ToString();

            yield return new WaitForSeconds(1.0f);
            time--;
        }

        if (WaveCDText != null)
            WaveCDText.text = "Wave " + wave.ToString();

        yield return new WaitForSeconds(1.0f);

        if (WaveCDText != null)
            WaveCDText.text = "";
    }
}
