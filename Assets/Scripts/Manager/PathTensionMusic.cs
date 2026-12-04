using UnityEngine;
using System.Collections;

public class PathTensionMusic : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public Terrain terrain;
    public int pathTextureIndex = 0;

    public AudioSource ambientSource; // NORMAL MÜZÝK
    public AudioSource tensionSource; // GERÝLÝM MÜZÝÐÝ

    [Header("Settings")]
    public float offPathDelay = 3f;
    public float textureThreshold = 0.5f;
    public float fadeSpeed = 1.5f;
    public float tensionMaxVolume = 0.7f;

    private TerrainData terrainData;
    private Vector3 terrainPos;

    private float offPathTimer;
    private bool isOnPath = true;
    private Coroutine fadeRoutine;

    private void Start()
    {
        terrainData = terrain.terrainData;
        terrainPos = terrain.transform.position;

        // Ambient her zaman çalsýn
        if (!ambientSource.isPlaying)
            ambientSource.Play();

        tensionSource.volume = 0f;
    }

    private void Update()
    {
        bool currentlyOnPath = IsPlayerOnPath();

        if (currentlyOnPath)
        {
            offPathTimer = 0f;

            if (tensionSource.isPlaying)
            {
                FadeOutTension();
            }
        }
        else
        {
            offPathTimer += Time.deltaTime;

            if (offPathTimer >= offPathDelay && !tensionSource.isPlaying)
            {
                FadeInTension();
            }
        }

        isOnPath = currentlyOnPath;
    }

    private void FadeInTension()
    {
        if (!tensionSource.isPlaying)
            tensionSource.Play();

        if (fadeRoutine != null)
            StopCoroutine(fadeRoutine);

        fadeRoutine = StartCoroutine(FadeVolume(tensionSource, tensionMaxVolume));
    }

    private void FadeOutTension()
    {
        if (fadeRoutine != null)
            StopCoroutine(fadeRoutine);

        fadeRoutine = StartCoroutine(FadeVolume(tensionSource, 0f));
    }

    private IEnumerator FadeVolume(AudioSource source, float target)
    {
        while (!Mathf.Approximately(source.volume, target))
        {
            source.volume = Mathf.MoveTowards(
                source.volume,
                target,
                fadeSpeed * Time.deltaTime
            );

            yield return null;
        }

        if (target == 0f)
            source.Stop();
    }

    private bool IsPlayerOnPath()
    {
        Vector3 pos = player.position;

        if (pos.x < terrainPos.x || pos.z < terrainPos.z ||
            pos.x > terrainPos.x + terrainData.size.x ||
            pos.z > terrainPos.z + terrainData.size.z)
        {
            return false;
        }

        float relativeX = (pos.x - terrainPos.x) / terrainData.size.x;
        float relativeZ = (pos.z - terrainPos.z) / terrainData.size.z;

        int mapX = Mathf.RoundToInt(relativeX * terrainData.alphamapWidth);
        int mapZ = Mathf.RoundToInt(relativeZ * terrainData.alphamapHeight);

        float[,,] alphaMap = terrainData.GetAlphamaps(mapX, mapZ, 1, 1);
        float pathWeight = alphaMap[0, 0, pathTextureIndex];

        return pathWeight >= textureThreshold;
    }
}
