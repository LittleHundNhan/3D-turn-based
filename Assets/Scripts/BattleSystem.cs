using JetBrains.Annotations;
using System;
using System.Collections;
using UnityEditor;
using UnityEngine;

public enum BattleState { START, PLAYERTURN, ENEMYTURN, WON, LOST}

public class BattleSystem : MonoBehaviour
{

    public GameObject playerPrefab;
    public GameObject enemyPrefab;

    public Transform playerBattleStation;
    public Transform enemyBattleStation;

    CharSet playerCharSet;
    CharSet enemyCharSet;
        

    private BattleState state;

     void Start(){

        state = BattleState.START;
        StartCoroutine(SetupBattle());
    }

    IEnumerator SetupBattle()
    {
        //GO stands for Game Object  (group of components make a game object)
        GameObject playerGO = Instantiate(playerPrefab, playerBattleStation);
        playerCharSet = playerGO.GetComponent<CharSet>();

        GameObject enemyGO = Instantiate(enemyPrefab, enemyBattleStation);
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
        if (state != BattleState.PLAYERTURN)
            return;
        Debug.Log("You are NOT a man... lady boy");
    }

    IEnumerator FleeAway()
    {
        //playerPrefab.x = x - deltatTime(x - small amount) over y amount of time
        yield return null;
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

        state = BattleState.ENEMYTURN;
        EnemyTurn();
    }

    

    void EnemyTurn()
    {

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
