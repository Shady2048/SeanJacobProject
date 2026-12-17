using UnityEngine;
using System.Collections.Generic;

public class saveState : MonoBehaviour
{

    // Static reference so any script can access this instance easily
    public static saveState instance { get; private set; }

    [System.Serializable]
    public class myPair
    {
        public EntityDataSO stats { get; set; }
        public bool exists { get; set; }
        public myPair(EntityDataSO statsNew, bool existsNew) {
            stats = statsNew;
            exists = existsNew;
        }
    }

    public List<myPair> enemies;
    public List<Vector2> collectedItems;

    public static bool returning = false;
    public static bool leaving = false;
    public static bool isPaused = false;
    public static Vector2? respawnPoint = null;
    public static PlayerControls controls;


    //audio manager
    public AudioClip progressSound;
    public AudioSource audioSource;


    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
        
        returning = false;
        controls = new PlayerControls();
    }

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        //for easy input control
        if(saveState.controls.Player.enabled){
            if(saveState.controls.Player.Pause.WasPressedThisFrame()){
                PauseGame();
            }
        }
    }

    public EntityDataSO getEnemy(string enemyType, EntityDataSO template){
        for(int i = 0; i < enemies.Count; i++){
            if(enemies[i].stats.IDName == enemyType && !enemies[i].exists){
                enemies[i].exists = true;
                return enemies[i].stats;
            }
        }


        if(returning) {Debug.Log("Enemy Data not found");}

        //if makes it here, it does not exist yet, needs to be created
        
        enemies.Add(new myPair(Instantiate(template), false));

        for(int i = 0; i < enemies.Count; i++){
            if(enemies[i].stats.IDName == enemyType && !enemies[i].exists){
                enemies[i].exists = true;
                return enemies[i].stats;
            }
        }

        return null;
    }

    public void allEnemiesDontExist(){
        for(int i = 0; i < enemies.Count; i++){
            enemies[i].exists = false;
        }
    }


    public List<EntityDataSO> getBattleEnemies(){
        List<EntityDataSO> endList;
        endList = new List<EntityDataSO>{};

        for(int i = 0; i < enemies.Count; i++){
            if(enemies[i].stats.isInBattle){
                endList.Add(enemies[i].stats);
            }
        }

        return endList;
    }

    public void clearAllEnemyData(){
        enemies.Clear();
        collectedItems.Clear();
    }

    public static void PauseGame()
    {
        if (!isPaused)
        {
            Time.timeScale = 0f; // Pauses physics and time-scaled movement
        }
        else
        {
            Time.timeScale = 1f; // Resumes normal speed
        }

        isPaused = !isPaused;
    }

    public void destroyItem(Vector2 position){
        collectedItems.Add(position);
    }
}
