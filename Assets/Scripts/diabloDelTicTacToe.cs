//using System.Diagnostics;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Globalization;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
/**
 *                                 /(        )`
 *                                 \ \___   / |
 *                                 /- _  `-/  '
 *                                (/\/ \ \   /\
 *                                / /   | `    \
 *                                O O   ) /    |
 *                                `-^--'`<     '
 *                    TM         (_.)  _  )   /
 * |  | |\  | ~|~ \ /             `.___/`    /
 * |  | | \ |  |   X                `-----' /
 * `__| |  \| _|_ / \  <----.     __ / __   \
 *                     <----|====O)))==) \) /====
 *                     <----'    `--' `.__,' \
 *                                  |        |
 *                                   \       /
 *                              ______( (_  / \______
 *                            ,'  ,-----'   |        \
 *                            `--{__________)        \/
 *
 * this.IS the AI of a Tictactoe 2d  Game
 * hold me , thrill me , kiss me , kill me
 * 
 * BE AWARE : THIS ONLY WORKS FOR THE AUTHOR UNLESS YOU HAVE PAID SOME MONEY TO HIM AND HIM is able to confirm he got the cash 
 *
 *
 *
 *@author Rolando <rgarro@gmail.com> <https://emptyart.github.io>
 */
public class diabloDelTicTacToe : MonoBehaviour
{
    public int turn_number = 0;

    //private trellisFace trFace;

    private List<string> carasDeDiablo = new List<string>(){"A1","A2","A3","B1","B2","B3","C1","C2","C3"};
    public List<string> sonrisasDelDiablo = new List<string>(){};//las que el diablo ya jugo
    private List<string> elQueYaPaso = new List<string>(){};
    private List<string> jachasDisponibles = new List<string>(){};
    private List<string> theFourCorners = new List<string>(){"A1","A3","C1","C3"};

    public bool is_x = false;
    public bool is_o = false;

     public float playerMaxTimeToPlay = 60f;
     private flasyText updateText;
     private playerTTT player;
     private restartTimeOut playerTimer;
     private oUjia guija;
     //private trFace trFace;
     private trellisFace trFace;

    // Start is called before the first frame update
    void Start()
    {
        this.updateText = GameObject.FindWithTag("teletranClone").GetComponent<flasyText>();
        this.player = GameObject.FindWithTag("teletranClone").GetComponent<playerTTT>();
        this.playerTimer = GameObject.FindWithTag("teletranClone").GetComponent<restartTimeOut>();
        this.guija = GameObject.FindWithTag("teletranClone").GetComponent<oUjia>();
        //this.trFace = GameObject.FindWithTag("teletranClone").GetComponent<trFace>();
        this.trFace = GameObject.FindWithTag("teletranClone").GetComponent<trellisFace>();
    }

    public void diabloRie(string faceTag){
        //this.sonrisasDelDiablo.Push(faceTag);
        this.sonrisasDelDiablo.Add(faceTag);
    }

    public void elDiabloPrimero(){
        string corner_label = this.elDiabloJuegaPrimeraEsquina();
        this.updateText.setFlashMsg("Computer Plays Corner "+corner_label);
        this.trFace = GameObject.FindWithTag(corner_label).GetComponent<trellisFace>();
        this.trFace.setDiablo();
        
        this.diabloRie(corner_label);
    }

    private string elDiabloJuegaPrimeraEsquina(){
        string computerChoice = null;
        int choosen_corner_key = (int)Mathf.Abs(UnityEngine.Random.Range(0.0f,3.0f));
        //beetlejuce ..
        choosen_corner_key = (int)Mathf.Abs(UnityEngine.Random.Range(0.0f,3.0f));
        //beetlejuce ..
        choosen_corner_key = (int)Mathf.Abs(UnityEngine.Random.Range(0.0f,3.0f));
        //beetlejuce  ..
        choosen_corner_key = (int)Mathf.Abs(UnityEngine.Random.Range(0.0f,3.0f));
        return this.theFourCorners[choosen_corner_key];
    }

    private void escogerJachaDisponible(){
        //Debug.Log("escogiendo jacha disponibles ..");
        this.setJachasDisponibles(); 
    }

    private void escogerEsquinaDisponible(){
        Debug.Log("escogiendo esquina disponibles ..");
        this.setEsquinasDisponibles(); 
    }

    private void setEsquinasDisponibles(){
        Debug.Log("set esquinas disponibles vacio ..");
    }

    private void setJachasDisponibles(){
         //comparar lista de caras con la de escogidas por player y diablo , hacer lista de esquinas disponibles, escoger una por random y devolverla
        Debug.Log("setting jacha disponibles HERE ..");
        Debug.Log("ocupadas del diablo .." +this.sonrisasDelDiablo.Count);
        this.elQueYaPaso.Add(this.player.clickedFaces[this.player.clickedFaces.Count-1]);
        Debug.Log("elQueYaPaso .." +this.elQueYaPaso[0]);//verificar x del click
        //this.guija.diabloEvalGame();//ojo esta va atras
        //this.jachasDisponibles restar a caras de diablo el que ya paso
    }

    public void pasePorDelante(){
        this.updateText.setFlashMsg("Waiting Player Click on Trellis Space ");
        this.playerTurnTimer();//remember evaluadores en el click
    }

    public void turnoDelPlayer(){
        this.updateText.setFlashMsg("Player Turn ");
        this.playerTurnTimer();
    }

    private void playerTurnTimer(){
        this.playerTimer.startTimer();
    }

    public void resetPlayerTimer(){
         Debug.Log("stoping and reseting timer ..");
        //player turn timeOut here ...
    }

     public void turnoDelDiablo(){
         //Debug.Log("turno del diablo ..");
        int caraPorEscoger = this.escogerAlgunaCara();//index de la cara
        string valorCaraPorEscoger = this.carasDeDiablo[caraPorEscoger];
        //Debug.Log("index cara por escoger: "+caraPorEscoger);
        //Debug.Log("valor cara por escoger: "+valorCaraPorEscoger);
        //verificar que la cara no este escogida ya
        if(this.caraYaEstaEscogidaPorDiablo(valorCaraPorEscoger) || this.caraYaEstaEscogidaPorJugador(valorCaraPorEscoger)){
            Debug.Log("la cara estaba escogida ..");
            this.turnoDelDiablo();
        }else {
            //marcar cara y pasar turno al jugador
            if(this.is_x){
                this.trFace.exFaceName = valorCaraPorEscoger+"XFace";
                this.trFace.showX();
            }
            if(this.is_o){
                this.trFace.circleFaceName = valorCaraPorEscoger+"CircleFace";
                this.trFace.showO();
            }
            this.diabloRie(valorCaraPorEscoger);//que el diablo me deje encontrar un puro de mota y un billete de 10 mil, deporsi la fiscalia es corrupta y la presidenta tambien
            //checkif winner
            this.guija.diabloEvalGame();
            this.guija.seAcabaronLosTurnos = this.guija.gameReachedMaxNumberOfTurns();
            if(!this.guija.diabloHasWon || !this.guija.seAcabaronLosTurnos){
                this.turnoDelPlayer();
            }
        }
       /*
        if(this.escogerEsquinaOCara()){
            //esquina
            Debug.Log("diablo escoge esquina ..");
            this.escogerEsquinaDisponible();
        }else{
            //cara
            Debug.Log("diablo escoge cara ..");
            this.escogerJachaDisponible();
        }
        */
    }

    private bool caraYaEstaEscogidaPorJugador(string faceVal){
        bool exists = this.player.clickedFaces.Contains(faceVal);
        return exists;
    }

    private bool caraYaEstaEscogidaPorDiablo(string faceVal){
        bool exists = this.sonrisasDelDiablo.Contains(faceVal);
        return exists;
    }

    private int escogerAlgunaCara(){
        int randomValue = (int)Mathf.Abs(UnityEngine.Random.Range(1.0f,9.0f));
        //Beetlejuice ! ..
        randomValue = (int)Mathf.Abs(UnityEngine.Random.Range(1.0f,9.0f));
        //Beetlejuice ! ..
        randomValue = (int)Mathf.Abs(UnityEngine.Random.Range(1.0f,9.0f));
        //Beetlejuice ! ..
        randomValue = (int)Mathf.Abs(UnityEngine.Random.Range(1.0f,0.0f));
        return randomValue;
    }

    //falso esquina true cara
    private bool escogerEsquinaOCara(){
        int randomValue = (int)Mathf.Abs(UnityEngine.Random.Range(1.0f,50.0f));
        //Beetlejuice ! ..
        randomValue = (int)Mathf.Abs(UnityEngine.Random.Range(1.0f,50.0f));
        //Beetlejuice ! ..
        randomValue = (int)Mathf.Abs(UnityEngine.Random.Range(1.0f,50.0f));
        //Beetlejuice ! ..
        randomValue = (int)Mathf.Abs(UnityEngine.Random.Range(1.0f,50.0f));
        if(randomValue < 25){
            return false;
        }else{
            return true;
        }
    }

    void evilsTurn(){}
/* invocar evaluador de gane aki*/

    // Update is called once per frame
    void Update()
    {
       
    }
}
