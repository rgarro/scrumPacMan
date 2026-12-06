using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
/**
 * ---------------------------
 * |       YES      NO       |
 * |                         |
 * |      ABCDEFGHIJKLM      |
 * |      NOPQRSTUVWXYZ      |
 * |                         |
 * |       1234567890        |
 * |                         |
 * |      x I LOVE YOU x     |
 * ---------------------------
 *  The dragon stood on the shore of the sea. 
 * And I saw a beast coming out of the sea. 
 * It had ten horns and seven heads, 
 * with ten crowns on its horns, 
 * and on each head a blasphemous name. 
 *      DOUTONE REBEL 13 , Playa Azul 14 knots North ....
 * 
 *
 *
 *
 *@author Rolando <rgarro@gmail.com> <https://emptyart.github.io>
 */
public class oUjia : MonoBehaviour
{
    
    private List<string> LineA1 = new List<string>(){"A1","B2","C3"};//C# type
    private List<string> LineA2 = new List<string>(){"A3","B2","C1"};
    private List<string> LineA3 = new List<string>(){"A2","B2","C2"};
    private List<string> LineA4 = new List<string>(){"A1","B1","C1"};
    private List<string> LineA5 = new List<string>(){"A3","B3","C3"};
    private List<string> LineA6 = new List<string>(){"A1","A2","A3"};
    private List<string> LineB1 = new List<string>(){"B1","B2","B3"};
    private List<string> LineC1 = new List<string>(){"C1","C2","C3"};

    private playerTTT player;
    private diabloDelTicTacToe diablo;

    public string diabloGano = "Computer Wins";
    public string playerGano = "Gol del Player";
    private flasyText updateText;

    public GameObject TallyA1;
    public GameObject TallyA2;
    public GameObject TallyA3;
    public GameObject TallyA4;
    public GameObject TallyA5;
    public GameObject TallyA6;
    public GameObject TallyB1;
    public GameObject TallyC1;   

    private bool diabloHasWon = false;
    private bool playerHasWon = false;
    public bool seAcabaronLosTurnos = false;     

    // Start is called before the first frame update
    void Start()
    {
        this.diablo = GameObject.FindWithTag("teletranClone").GetComponent<diabloDelTicTacToe>();
        this.player = GameObject.FindWithTag("teletranClone").GetComponent<playerTTT>();
        this.updateText = GameObject.FindWithTag("teletranClone").GetComponent<flasyText>();
    }

    public void playerEvalGame(){
Debug.Log("playerEvalGame..");
      if(this.findTallyLineA1InPlayer()||this.findTallyLineA2InPlayer()||this.findTallyLineA3InPlayer()||this.findTallyLineA4InPlayer()||this.findTallyLineA5InPlayer()||this.findTallyLineA6InPlayer()||this.findTallyLineB1InPlayer()||this.findTallyLineC1InPlayer()){
        this.playerHasWon = true;
      }
    }

       public bool diabloEvalGame(){
Debug.Log("oujia evaluando el gane diablo..");
        if(this.findTallyLineA1InDiablo()||this.findTallyLineA2InDiablo()||this.findTallyLineA3InDiablo()||this.findTallyLineA4InDiablo()||this.findTallyLineA5InDiablo()||this.findTallyLineA6InDiablo()||this.findTallyLineB1InDiablo()||this.findTallyLineC1InDiablo()){
            this.diabloHasWon = true;
        }
    }

    public bool gameReachedMaxNumberOfTurns(){
        int counted_turns = this.diablo.sonrisasDelDiablo.Count() + this.player.clickedFaces.Count();
        if(counted_turns < 9){
            return false;
        }else{
            return true;
        }
    }

    bool findTallyInFaces(List<string> clickedFaces){
        bool existsContains = false;//bowling Tenacios D
Debug.Log("hay tally o no?.."); //dinosaurs.Contains("Deinonychus")); 
Debug.Log("clickedfaces:"+clickedFaces.Contains("A1"));
        //bool existsContains = clickedFaces.Contains(this.LineA1);// first check if entire list might be found or need an extra iteration
        return existsContains;
    }

    void playerWins(){
        this.updateText.setFlashMsg("Player Won !!");
    }

    void ganaElDiablo(){
        this.updateText.setFlashMsg("Computer Won !!");
    }

    void empate(){
        this.updateText.setFlashMsg("JUEGO EMPATADO !!");
    }

    private void tallyTHeWin(){}


    /** tallys del player **/
    private bool findTallyLineA1InPlayer(){
        bool result = false;
        int timesFound = 0;
        foreach (string face in this.LineA1)
        {
            if(this.player.clickedFaces.Contains(face)){
                timesFound = timesFound + 1;
            }
        }
        if(timesFound == 3){
            result = true;
        }
        return result;
    }

    private bool findTallyLineA2InPlayer(){
        bool result = false;
        int timesFound = 0;
        foreach (string face in this.LineA2)
        {
            if(this.player.clickedFaces.Contains(face)){
                timesFound = timesFound + 1;
            }
        }
        if(timesFound == 3){
            result = true;
        }
        return result;
    }

    private bool findTallyLineA3InPlayer(){
        bool result = false;
        int timesFound = 0;
        foreach (string face in this.LineA3)
        {
            if(this.player.clickedFaces.Contains(face)){
                timesFound = timesFound + 1;
            }
        }
        if(timesFound == 3){
            result = true;
        }
        return result;
    }

    private bool findTallyLineA4InPlayer(){
        bool result = false;
        int timesFound = 0;
        foreach (string face in this.LineA4)
        {
            if(this.player.clickedFaces.Contains(face)){
                timesFound = timesFound + 1;
            }
        }
        if(timesFound == 3){
            result = true;
        }
        return result;
    }

    private bool findTallyLineA5InPlayer(){
        bool result = false;
        int timesFound = 0;
        foreach (string face in this.LineA5)
        {
            if(this.player.clickedFaces.Contains(face)){
                timesFound = timesFound + 1;
            }
        }
        if(timesFound == 3){
            result = true;
        }
        return result;
    }

    private bool findTallyLineA6InPlayer(){
        bool result = false;
        int timesFound = 0;
        foreach (string face in this.LineA6)
        {
            if(this.player.clickedFaces.Contains(face)){
                timesFound = timesFound + 1;
            }
        }
        if(timesFound == 3){
            result = true;
        }
        return result;
    }

    private bool findTallyLineB1InPlayer(){
        bool result = false;
        int timesFound = 0;
        foreach (string face in this.LineB1)
        {
            if(this.player.clickedFaces.Contains(face)){
                timesFound = timesFound + 1;
            }
        }
        if(timesFound == 3){
            result = true;
        }
        return result;
    }

    private bool findTallyLineC1InPlayer(){
        bool result = false;
        int timesFound = 0;
        foreach (string face in this.LineC1)
        {
            if(this.player.clickedFaces.Contains(face)){
                timesFound = timesFound + 1;
            }
        }
        if(timesFound == 3){
            result = true;
        }
        return result;
    }
    /**tallys del diablo**/
    private void findTallyLineA1InDiablo(){
        bool result = false;
        int timesFound = 0;
        foreach (string face in this.LineA1)
        {
            if(this.diablo.sonrisasDelDiablo.Contains(face)){
                timesFound = timesFound + 1;
            }
        }
        if(timesFound == 3){
            result = true;
        }
        return result;
    }

    private void findTallyLineA2InDiablo(){
        bool result = false;
        int timesFound = 0;
        foreach (string face in this.LineA2)
        {
            if(this.diablo.sonrisasDelDiablo.Contains(face)){
                timesFound = timesFound + 1;
            }
        }
        if(timesFound == 3){
            result = true;
        }
        return result;
    }

    private void findTallyLineA3InDiablo(){
        bool result = false;
        int timesFound = 0;
        foreach (string face in this.LineA3)
        {
            if(this.diablo.sonrisasDelDiablo.Contains(face)){
                timesFound = timesFound + 1;
            }
        }
        if(timesFound == 3){
            result = true;
        }
        return result;
    }

    private void findTallyLineA4InDiablo(){
        bool result = false;
        int timesFound = 0;
        foreach (string face in this.LineA4)
        {
            if(this.diablo.sonrisasDelDiablo.Contains(face)){
                timesFound = timesFound + 1;
            }
        }
        if(timesFound == 3){
            result = true;
        }
        return result;
    }

    private void findTallyLineA5InDiablo(){
        bool result = false;
        int timesFound = 0;
        foreach (string face in this.LineA5)
        {
            if(this.diablo.sonrisasDelDiablo.Contains(face)){
                timesFound = timesFound + 1;
            }
        }
        if(timesFound == 3){
            result = true;
        }
        return result;
    }

    private void findTallyLineA6InDiablo(){
        bool result = false;
        int timesFound = 0;
        foreach (string face in this.LineA6)
        {
            if(this.diablo.sonrisasDelDiablo.Contains(face)){
                timesFound = timesFound + 1;
            }
        }
        if(timesFound == 3){
            result = true;
        }
        return result;
    }

    private void findTallyLineB1InDiablo(){
        bool result = false;
        int timesFound = 0;
        foreach (string face in this.LineB1)
        {
            if(this.diablo.sonrisasDelDiablo.Contains(face)){
                timesFound = timesFound + 1;
            }
        }
        if(timesFound == 3){
            result = true;
        }
        return result;
    }

    private void findTallyLineC1InDiablo(){
        bool result = false;
        int timesFound = 0;
        foreach (string face in this.LineC1)
        {
            if(this.diablo.sonrisasDelDiablo.Contains(face)){
                timesFound = timesFound + 1;
            }
        }
        if(timesFound == 3){
            result = true;
        }
        return result;
    }

    /****/

    // Update is called once per frame
    void Update()
    {
        //bubble winner to the update
        if(this.diabloHasWon){
Debug.Log("Diablo mas hijueputa..");
            this.ganaElDiablo();
        }
        if(this.playerHasWon){
Debug.Log("fume a los tres ganes");
            this.playerWins();
        }
        if(this.seAcabaronLosTurnos){
            Debug.Log("les gano beetlejuice");
            this.empate();
        }
    }
}
