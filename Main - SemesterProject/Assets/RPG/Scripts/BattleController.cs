using Unity.VisualScripting;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
// hi jacob :)
enum BattleState { 
    START, //First State, used to set up the fight before player is allowed to take action.
    PLAYERTURN_START, // Player Starts turn.
    PLAYERTURN_SELECT, // Player is selecting a target
    PLAYERTURN_ACTION, // Player has chosen an action, waiting for the action to finish.
    PLAYERTURN_RUN, // Player chooses to run from battle.
    ENEMYTURN_START, // Enemy Starts turn.
    ENEMYTURN_ACTION,  // Enemy attacks happen 
    ENEMYTURN_CHECK, // Check if there is another enemy.
    PLAYER_LOST, // Player has lost the battle.
    ENDWIN, // Player has won the battle.
    ENDLOSE, // Player has lost the battle.
    ENDPREMATURE  // Player leaves battle by running, or Enemy has forced player out of battle.
};
// Action chosen by the player, used to determine what action to take during the PLAYERTURN_ACTION state.
enum PlayerAction { 
    ATTACK_BASIC, 
    ATTACK_SKILLED, 
    ITEM 
};
public class BattleController : MonoBehaviour
{
    BattleState state;
    PlayerAction action;

    [Header("Player")]
    public GameObject player;
    public GameObject AnimatorObj;
    private Animator playerAnimator;

    [Header("Player Position")]
    public Transform playerPosition;

    [Header("Enemies")]
    List<GameObject> enemies = new List<GameObject>();
    public GameObject enemyPrefab; // Prefab for the enemy GameObject.

    [Header("Enemy Formations")]
    public Transform[] enemyFormations;

    // UI

    [Header("Action Menu")]
    public GameObject actionMenu;
    [Header("ActionButtons")]
    public GameObject fightButton;
    public GameObject skillsButton;
    public GameObject itemsButton;
    public GameObject runButton;

    [Header("Selection")]
    public GameObject selectionIndicator;
    public GameObject selectionPanel;
    public TextMeshProUGUI selectionText;

    private int selectedEnemyIndex = 0; // Index of the currently selected enemy in the enemies list.
    private int attackingEnemyIndex = 0; // Index of the currently attacking enemy in the enemies list.

    [Header("PlayerStatUIPrefab")]
    public GameObject playerStatUIPrefab;

    [Header("Enemy Healthbar Prefab")]
    public GameObject enemyHealthbarPrefab;

    [Header("Enemy Canvas")]
    public Canvas enemyCanvas;
    private List<GameObject> enemyHealthbars;

    [Header("Battle Update Text")]
    public TextMeshProUGUI battleUpdateText;

    [Header("Audio")]
    public AudioClip playerDamageSound;
    public AudioClip playerAttackSound;
    private AudioSource audioSource;
    public AudioClip healSound;
    public AudioClip buttonClickSound;


    public class minMaxRange
    {
        public int min;
        public int max;
    }


    [Header("RPG Random Ranges")]
    public int playerAtkDMGRangeMIN = -2;
    public int playerAtkDMGRangeMAX = 5;
    public int playerSkilledAtkDMGRangeMIN = -2;
    public int playerSkilledAtkDMGRangeMAX = 3;
    public int playerSkilledAttackMult = 2;
    public int playerSkilledSPCost = 4;
    public int playerHealRangeMIN = 7;
    public int playerHealRangeMAX = 13;
    public int playerRecoverSPCost = 2;
    public int playerCritChance = 25; // out of 100
    public int playerSkillCritChance = 25; // out of 100
    public int playerCritMult = 3;



    private bool playerActionTaken = false; //just used to make sure the player action function only is called once.

    public List<EntityDataSO> enemyData;

    bool readyToSelect = false;

    void Awake(){
        enemyData = saveState.instance.getBattleEnemies();

        // Instantiate enemies based on the enemyData list
        for (int i = 0; i < enemyData.Count; ++i)
        {
            GameObject newEnemy = Instantiate(enemyPrefab, Vector3.zero, Quaternion.identity);
            newEnemy.GetComponent<Entity>().data = enemyData[i];

            if(enemyData[i].RPGAnimationController != null)
            {
                newEnemy.GetComponent<Animator>().runtimeAnimatorController = enemyData[i].RPGAnimationController;
            }

            enemies.Add(newEnemy);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        saveState.controls.RPG_UI.Enable(); // Make sure to disable RPG controls when this scene finishes.

        audioSource = GetComponent<AudioSource>();

        state = BattleState.START;
        SetupBattle();

        playerAnimator = AnimatorObj.GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        // enables / disables action menu:
        if (state == BattleState.PLAYERTURN_START) actionMenu.SetActive(true);
        else actionMenu.SetActive(false);

        // shows/hides selection triangle
        if (state == BattleState.PLAYERTURN_SELECT)
        {
            selectionIndicator.SetActive(true);
            selectionPanel.SetActive(true);
        }
        else
        {
            selectionIndicator.SetActive(false);
            selectionPanel.SetActive(false);
        }

        switch (state)
        {
            case BattleState.PLAYERTURN_START:
           
                playerActionTaken = false; // Reset the player action taken flag for the next turn.
                battleUpdateText.text = "What will " + player.GetComponent<Entity>().data.Name + " do?";
                readyToSelect = false;

                if (EventSystem.current.currentSelectedGameObject == null)
                {
                    EventSystem.current.SetSelectedGameObject(fightButton);
                }

                break;

            case BattleState.PLAYERTURN_SELECT:
                //if (enemies[selectedEnemyIndex].GetComponent<Entity>().data.HP <= 0)
                //{
                //    // If the selected enemy is dead, automatically move to the next alive enemy.
                //    while (enemies[selectedEnemyIndex].GetComponent<Entity>().data.HP <= 0)
                //    {
                //        selectedEnemyIndex++;
                //        if (selectedEnemyIndex >= enemies.Count) selectedEnemyIndex = 0; // Wrap around if we reach the end of the list.
                //        Debug.Log("selectedEnemyIndex AT START: " + selectedEnemyIndex);
                //    }
                //}

                selectionIndicator.transform.position = enemies[selectedEnemyIndex].transform.position + new Vector3(-2, 0, 0);
                selectionText.text = enemies[selectedEnemyIndex].GetComponent<Entity>().data.Name;
                
                if (saveState.controls.RPG_UI.enabled && readyToSelect)
                {
                    if(saveState.controls.RPG_UI.Down.WasPerformedThisFrame())
                    {
                        selectedEnemyIndex--;
                        if (selectedEnemyIndex < 0) selectedEnemyIndex = enemies.Count - 1;
                        //Debug.Log("selectedEnemyIndex: " + selectedEnemyIndex);

                        while (enemies[selectedEnemyIndex].GetComponent<Entity>().data.HP <= 0)
                        {
                            selectedEnemyIndex--;
                            if (selectedEnemyIndex < 0) selectedEnemyIndex = enemies.Count - 1;
                            //Debug.Log("selectedEnemyIndex: " + selectedEnemyIndex);
                        }
                    }
                    if (saveState.controls.RPG_UI.Up.WasPerformedThisFrame())
                    {
                        selectedEnemyIndex++;
                        if (selectedEnemyIndex >= enemies.Count) selectedEnemyIndex = 0;
                        //Debug.Log("selectedEnemyIndex: " + selectedEnemyIndex);

                        while (enemies[selectedEnemyIndex].GetComponent<Entity>().data.HP <= 0)
                        {
                            selectedEnemyIndex++;
                            if (selectedEnemyIndex >= enemies.Count) selectedEnemyIndex = 0;
                            //Debug.Log("selectedEnemyIndex: " + selectedEnemyIndex);
                        }
                    }
                    if (saveState.controls.RPG_UI.Select.WasPressedThisFrame() && saveState.controls.RPG_UI.Select.IsPressed())
                    {
                        state = BattleState.PLAYERTURN_ACTION;
                        playerActionTaken = false; // Reset the player action taken flag for the next turn.

                        //Debug.Log("Selected Enemy: " + enemies[selectedEnemyIndex].GetComponent<Entity>().data.Name);
                    }
                    if(saveState.controls.RPG_UI.Return.WasPerformedThisFrame())
                    {
                        state = BattleState.PLAYERTURN_START;
                    }

                }

                if (saveState.controls.RPG_UI.Select.WasReleasedThisFrame() || saveState.controls.RPG_UI.Down.WasPerformedThisFrame() || saveState.controls.RPG_UI.Up.WasPerformedThisFrame())
                {
                    readyToSelect = true;
                }

                break;
            case BattleState.PLAYERTURN_ACTION:
                if(!playerActionTaken)
                {
                    playerAction();
                    playerActionTaken = true;
                } 
                break;
            case BattleState.PLAYERTURN_RUN:
                reportBattleUpdate(player.GetComponent<Entity>().data.Name + " ran away!", BattleState.ENDPREMATURE);

                playerAnimator.SetTrigger("Run");
                player.transform.localScale = new Vector3(-4, 4, 4); // Flip the player to face left when running away.
                player.transform.Translate(new Vector3(-10f * Time.deltaTime,0,0));

                break;
            case BattleState.ENEMYTURN_START:
                if (areAllEnemiesDead())
                {
                    reportBattleUpdate(
                        "You won! :)",
                        BattleState.ENDWIN
                    );
                }
                else
                {
                    enemyTurn();
                }

                break;
            case BattleState.ENEMYTURN_CHECK:
                // checking here if there are any more enemies that have yet to attack.
                if (attackingEnemyIndex + 1 < enemies.Count)
                {
                    attackingEnemyIndex++;
                    state = BattleState.ENEMYTURN_START;
                }
                else
                {
                    attackingEnemyIndex = 0; // Reset the attacking enemy index for the next turn.
                    state = BattleState.PLAYERTURN_START;
                }
                break;
            case BattleState.PLAYER_LOST:
                reportBattleUpdate(
                    "You lost! :(",
                    BattleState.ENDLOSE
                );
                break;
            case BattleState.ENDWIN:
                leaveSceneTo("Platformer");

                break;
            case BattleState.ENDLOSE:
                leaveSceneTo("Retry");

                break;
            case BattleState.ENDPREMATURE:
                leaveSceneTo("Platformer");
                break;
        }
    }

    void leaveSceneTo(string sceneName)
    {
        saveState.returning = true;
        saveState.controls.RPG_UI.Disable();

        SceneManager.LoadScene(sceneName);
    }

    void SetupBattle()
    {
        player.transform.position = playerPosition.position;
        SetupEnemyPositions();
        //CreateEnemyHealthbars();
        UpdateMenus();

        state = BattleState.PLAYERTURN_START;
    }

    // Sets up enemy positions based on the number of enemies in the battle. The enemy formations are set up in the
    // Unity Editor and are referenced here to position the enemies correctly.
    private void SetupEnemyPositions()  
    {
        switch (enemies.Count) // Manually have to add enemy positions for each formation.
        {
            case 1: // 1 enemy
                enemies[0].transform.position = enemyFormations[enemies.Count - 1].Find("Center").position;
                break;
            case 2: // 2 enemies
                enemies[0].transform.position = enemyFormations[enemies.Count - 1].Find("Top").position;
                enemies[1].transform.position = enemyFormations[enemies.Count - 1].Find("Bottom").position;
                break;
            case 3:
                enemies[0].transform.position = enemyFormations[enemies.Count - 1].Find("Top").position;
                enemies[1].transform.position = enemyFormations[enemies.Count - 1].Find("Center").position;
                enemies[2].transform.position = enemyFormations[enemies.Count - 1].Find("Bottom").position;
                break;
        }
    }

    private void UpdateMenus()
    {
        playerStatUIPrefab.GetComponent<PlayerStatUI>().UpdateUI();

        if(player.GetComponent<Entity>().data.SP >= playerSkilledSPCost)
        {
            skillsButton.GetComponent<Button>().interactable = true;
        }
        else
        {
            skillsButton.GetComponent<Button>().interactable = false;
        }

        if (player.GetComponent<Entity>().data.SP >= playerRecoverSPCost)
        {
            itemsButton.GetComponent<Button>().interactable = true;
        }
        else
        {
            itemsButton.GetComponent<Button>().interactable = false;
        }

        for (int i = 0; i < enemies.Count; i++)
        {
            // Update the enemy healthbars to reflect the current HP of each enemy.
            enemies[i].GetComponent<EnemyHealthbarController>().UpdateHealthbar(enemies[i].GetComponent<Entity>().data.HP, enemies[i].GetComponent<Entity>().data.MaxHP);
            
        }
    }

    public void onFightButtonClicked()
    {
        //Debug.Log("Pressed Fight");
        action = PlayerAction.ATTACK_BASIC;

        audioSource.PlayOneShot(buttonClickSound);

        state = BattleState.PLAYERTURN_SELECT;
    }
    public void onSkillsButtonClicked()
    {
        //Debug.Log("Pressed Skills");
        if(player.GetComponent<Entity>().data.SP >= playerSkilledSPCost)
        {
            action = PlayerAction.ATTACK_SKILLED;
            state = BattleState.PLAYERTURN_ACTION;
            audioSource.PlayOneShot(buttonClickSound);
        }
        else
        {
            //Debug.Log("Not enough SP");
        }

    }
    public void onItemsButtonClicked()
    {
        action = PlayerAction.ITEM;
        state = BattleState.PLAYERTURN_ACTION;
        audioSource.PlayOneShot(buttonClickSound);
        // dont need a selection state for items, since there is only one item for now.
    }
    public void onRunButtonClicked()
    {
        //Debug.Log("Pressed Run");
        audioSource.PlayOneShot(buttonClickSound);
        state = BattleState.PLAYERTURN_RUN;
    }

    void playerAction()
    {
        switch (action)
        {
            case PlayerAction.ATTACK_BASIC:
                ACTION_basicAttack();
                break;
            case PlayerAction.ATTACK_SKILLED:
                ACTION_skilledAttack();
                break;
            case PlayerAction.ITEM:
                ACTION_item();
                break;
        }
        
    }

    void ACTION_basicAttack()
    {
        playerAnimator.SetTrigger("Attack");
        enemies[selectedEnemyIndex].GetComponent<Animator>().SetTrigger("Hurt");
        audioSource.PlayOneShot(playerAttackSound);

        bool crit = rollForCrit(playerCritChance);

        
        (int dmg, bool isDead) dmgResult = enemies[selectedEnemyIndex].GetComponent<Entity>().Damage(player.GetComponent<Entity>().data.Attack + Random.Range(playerAtkDMGRangeMIN, playerAtkDMGRangeMAX * (crit ? playerCritMult : 1)));
        //Debug.Log("Enemy HP: " + enemies[selectedEnemyIndex].GetComponent<Entity>().data.HP);
        UpdateMenus();
        state = BattleState.PLAYERTURN_ACTION;
        reportBattleUpdate(
            player.GetComponent<Entity>().data.Name + " attacks " + enemies[selectedEnemyIndex].GetComponent<Entity>().data.Name + " for " + dmgResult.dmg + " damage!" + (crit ? " It's a Critical Hit!" : ""),
            BattleState.ENEMYTURN_START
            );
    }

    void ACTION_skilledAttack()
    {
        skilledActionAnimationAndSounds();

        bool crit = rollForCrit(playerSkillCritChance);

        int attackDamage = (player.GetComponent<Entity>().data.Attack + Random.Range(playerSkilledAtkDMGRangeMIN, playerSkilledAtkDMGRangeMAX)) * playerSkilledAttackMult * (crit ? playerCritMult : 1);

        for(int i = 0; i < enemies.Count; ++i)
        {
            (int dmg, bool isDead) dmgResult = enemies[i].GetComponent<Entity>().Damage(attackDamage);
        }
        player.GetComponent<Entity>().data.SP -= playerSkilledSPCost;
        //Debug.Log("Enemy HP: " + enemies[selectedEnemyIndex].GetComponent<Entity>().data.HP);
        UpdateMenus();
        state = BattleState.PLAYERTURN_ACTION;
        reportBattleUpdate(
            player.GetComponent<Entity>().data.Name + " strongly attacks all enemies!" + (crit ? " It's a Critical Hit!" : ""),
            BattleState.ENEMYTURN_START, 1.7f
            );


    }

    void skilledActionAnimationAndSounds()
    {
        StartCoroutine(skilledAnimationAndSoundsIENUM(0.0f));
        StartCoroutine(skilledAnimationAndSoundsIENUM(0.3f));
        StartCoroutine(skilledAnimationAndSoundsIENUM(0.6f));

    }

    IEnumerator skilledAnimationAndSoundsIENUM(float delay)
    {
        yield return new WaitForSeconds(delay);
        playerAnimator.SetTrigger("Attack");
        for (int i = 0; i < enemies.Count; ++i)
            enemies[i].GetComponent<Animator>().SetTrigger("Hurt");
        audioSource.PlayOneShot(playerAttackSound);
    }

    void ACTION_item()
    {
        playerFlash(Color.blue);

        int heal = Random.Range(playerHealRangeMIN,playerHealRangeMAX);
        player.GetComponent<Entity>().data.SP -= playerRecoverSPCost;
        //Debug.Log("Pressed Items");
        player.GetComponent<Entity>().Heal(heal);
        reportBattleUpdate(player.GetComponent<Entity>().data.Name + " healed " + heal + " HP!", BattleState.ENEMYTURN_START);
        UpdateMenus();
        state = BattleState.PLAYERTURN_ACTION;

        audioSource.PlayOneShot(healSound);
    }



    void enemyTurn()
    { 
        if(enemies[attackingEnemyIndex].GetComponent<Entity>().data.HP <= 0)
        {
            state = BattleState.ENEMYTURN_CHECK; // Skip dead enemies and check the next one.
            if (attackingEnemyIndex == selectedEnemyIndex)
            {
                selectedEnemyIndex = (selectedEnemyIndex + 1) % enemies.Count; // Move selection to the next enemy if the selected one is dead.
            }
            return;

        }

        
        enemies[attackingEnemyIndex].GetComponent<Animator>().SetTrigger("Attack");
        audioSource.PlayOneShot(playerDamageSound);
        playerFlash(Color.red);

        (int dmg, bool isDead) dmgResult = player.GetComponent<Entity>().Damage(enemies[attackingEnemyIndex].GetComponent<Entity>().data.Attack + Random.Range(-2,2));
        UpdateMenus();
        state = BattleState.ENEMYTURN_ACTION;

        if (player.GetComponent<Entity>().data.HP <= 0) // player dead
        {
            reportBattleUpdate(
                enemies[attackingEnemyIndex].GetComponent<Entity>().data.Name + " attacks " + player.GetComponent<Entity>().data.Name + " for " + dmgResult.dmg + " damage! ",
                BattleState.PLAYER_LOST
                );
        }
        else // check next enemy
        {
            reportBattleUpdate(
                enemies[attackingEnemyIndex].GetComponent<Entity>().data.Name + " attacks " + player.GetComponent<Entity>().data.Name + " for " + dmgResult.dmg + " damage!",
                BattleState.ENEMYTURN_CHECK
            );
        }

    }

    bool areAllEnemiesDead()
    {
        foreach (GameObject enemy in enemies)
        {
            if (enemy.GetComponent<Entity>().data.HP > 0)
            {
                return false;
            }
        }
        return true;
    }

    //used by Entity.cs
    public EntityDataSO getEnemyData()
    {
        for(int i = 0; i < enemyData.Count; ++i)
        {
            //Debug.Log("Checking enemy data: " + enemyData[i].Name);
            if (enemyData[i].isInBattle)
            {
                enemyData[i].isInBattle = false;  
                return enemyData[i];
            }
        }
        return null;
    }

    void reportBattleUpdate(string update, BattleState nextState, float delay = 1.2f)
    {
        battleUpdateText.text = update;
        //Debug.Log(update);
        StartCoroutine(reportBattleUpdateIENUM(nextState));
    }
    private IEnumerator reportBattleUpdateIENUM(BattleState nextState, float delay = 1.2f)
    { 
        yield return new WaitForSeconds(delay);
        state = nextState;
    }

    void playerFlash(Color color)
    {
        StartCoroutine(playerFlashIENUM(color));
    }

    IEnumerator playerFlashIENUM(Color color)
    { 
        Color originalColor = AnimatorObj.GetComponent<SpriteRenderer>().color;
        AnimatorObj.GetComponent<SpriteRenderer>().color = color;
        yield return new WaitForSeconds(0.2f);
        AnimatorObj.GetComponent<SpriteRenderer>().color = originalColor;
    }

    bool rollForCrit(int chance)
    {
        return Random.Range(1, 100) <= chance;
    }
}
