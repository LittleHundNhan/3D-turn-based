using JetBrains.Annotations;
using System;
using System.Collections;
using UnityEditor;
using UnityEngine;

public enum BattleState { START, PLAYERTURN, ENEMYTURN, WON, LOST, FLEE}

public class BattleSystem : MonoBehaviour
{

    public GameObject playerPrefab;
    public GameObject enemyPrefab;

    public Transform playerBattleStation;
    public Transform enemyBattleStation;

    CharSet playerCharSet;
    CharSet enemyCharSet;

    GameObject playerGO;
    GameObject enemyGO;

    public float fleeSpeed;
    public float fleeDuration;

    private BattleState state;

     void Start(){

        state = BattleState.START;
        StartCoroutine(SetupBattle());
    }

    IEnumerator SetupBattle()
    {
        //GO stands for Game Object  (group of components make a game object)
        playerGO = Instantiate(playerPrefab, playerBattleStation);
        playerCharSet = playerGO.GetComponent<CharSet>();

        enemyGO = Instantiate(enemyPrefab, enemyBattleStation);
        enemyCharSet = enemyGO.GetComponent<CharSet>();

        Debug.Log("Battle Started");

        yield return new WaitForSeconds(2f);

        PlayerTurn(); 
    }

    void PlayerTurn()
    {
        state = BattleState.PLAYERTURN;
        Debug.Log("player turn");

        //if button press x (currently projected button) then OnAttackButton()

        //currently visible button for testing purposes.

    }

    public void OnAttackButton()
    {
        if (state != BattleState.PLAYERTURN)
            return;

        StartCoroutine(PlayerAttack());

    }

    public IEnumerator PlayerAttack()
    {
        //dmg enemy
        bool isDead = enemyCharSet.TakeDmg(playerCharSet.dmg);

        Debug.Log("Attack was successful");

        state = BattleState.ENEMYTURN;

        yield return new WaitForSeconds(.2f);

        //check if enemy dead
        if (isDead)
        {
            state = BattleState.WON;
            Debug.Log("YOU WON!!!");
        }
        else
        {
            //change state on what happened
            EnemyTurn();
        }
    }

    public void OnFleeButton()
    {
        if (state != BattleState.PLAYERTURN || state == BattleState.FLEE)
            return;
        Debug.Log("You are NOT a man... lady boy");
        state = BattleState.FLEE;
        StartCoroutine(FleeAway());
    }

    IEnumerator FleeAway()
    {
        //do charge to run away
        float timePassed = 0f;
        while (timePassed < fleeDuration)
        {
            playerGO.transform.Translate(fleeSpeed * Time.deltaTime * Vector3.left);

            timePassed += Time.deltaTime;
            //update movement animation
            //run backward

            yield return null;
        }
        
    }
    
    public void OnHealButton()
    {
        if (state != BattleState.PLAYERTURN)
            return;
        Debug.Log("before heal: " + playerCharSet.currHp);
        playerCharSet.currHp += 5;
        Debug.Log("after heal: " + playerCharSet.currHp);

        if (playerCharSet.currHp > playerCharSet.maxHp)
        {
            playerCharSet.currHp = playerCharSet.maxHp;
        }
        Debug.Log("Final hp: " + playerCharSet.currHp);

        EnemyTurn();
    }

    

    void EnemyTurn()
    {
        state = BattleState.ENEMYTURN;
        Debug.Log("enemy turn");

        bool isDead = playerCharSet.TakeDmg(enemyCharSet.dmg);
        Debug.Log("enemy ATTACKS!");
        if (isDead)
        {
            Debug.Log("YOU LOST");
            state = BattleState.LOST;
        }
        else
        {
            //change state on what happened
            PlayerTurn();
        }
    }
}
