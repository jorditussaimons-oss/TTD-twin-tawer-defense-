using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemy;
    public GameObject fastEnemy;
    public GameObject tankEnemy;
    public TextAsset levelsJson;
    public Transform target;

    private float timeCounter = 0;
    private int currentLevel = 0;
    private LevelData[] levels;

    [System.Serializable]
    public class LevelData
    {
        public int level;
        public float spawnRate;
        public int normal, fast, tank;
    }

    [System.Serializable]
    public class LevelList
    {
        public LevelData[] levels;
    }

    void Start()
    {
        levels = JsonUtility.FromJson<LevelList>(levelsJson.text).levels;
    }

    void Update()
    {
        if (currentLevel >= levels.Length) return;

        LevelData level = levels[currentLevel];
        int total = level.normal + level.fast + level.tank;

        if (total == 0)
        {
            currentLevel++;
            return;
        }

        if (timeCounter > level.spawnRate)
        {
            int random = Random.Range(0, total);
            GameObject prefab;

            if (random < level.normal)
            {
                prefab = enemy;
                level.normal--;
            }
            else if (random < level.normal + level.fast)
            {
                prefab = fastEnemy;
                level.fast--;
            }
            else
            {
                prefab = tankEnemy;
                level.tank--;
            }

            GameObject newEnemy = Instantiate(prefab);
            newEnemy.transform.position = this.transform.position;
            newEnemy.GetComponent<Enemymovement>().target = target;
            timeCounter = 0;
        }
        else
        {
            timeCounter += Time.deltaTime;
        }
    }
}
