using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;
using UnityEngine.Rendering.PostProcessing;

public class GameScript : MonoBehaviour
{
    private enum GameState
    {
        Menu,
        Winbox,
        Game
    }

    private static Cell[,] grid;
    private static int[,] visualGrid;
    private static Policko[,] gameGrid;
    private static int gridSize;
    private static int mineCount;
    private static bool alive = true;
    [SerializeField] private GridLayoutGroup gridLayout;
    private static readonly float gridLayoutSize = 610f;
    private static bool minesSpawned;
    private static bool won;
    private static bool lost;
    private static GameState gameState;
    [SerializeField] private PostProcessVolume volume;
    private static int currentDifficulty;

    [SerializeField] private GameObject polickaParent;
    [SerializeField] private GameObject polickoPrefab;

    [SerializeField] private Sprite sUnrevealed;
    [SerializeField] private Sprite sRevealed;
    [SerializeField] private Sprite sFlag;
    [SerializeField] private Sprite sBomb;

    [SerializeField] private Sprite sOne;
    [SerializeField] private Sprite sTwo;
    [SerializeField] private Sprite sThree;
    [SerializeField] private Sprite sFour;
    [SerializeField] private Sprite sFive;
    [SerializeField] private Sprite sSix;
    [SerializeField] private Sprite sSeven;
    [SerializeField] private Sprite sEight;

    [SerializeField] private Animator bgAnim;
    [SerializeField] private Animator winBoxAnim;
    [SerializeField] private Animator menuAnim;

    [SerializeField] private TextMeshProUGUI wonLostText;

    [SerializeField] private TextMeshProUGUI flagsText;
    [SerializeField] private TextMeshProUGUI timeText;
    private static float timeFromStart;

    private Color brightBlue = new Color(0.2352941f, 0.9843137f, 0.9490196f, 1f);
    private Color brightRed = new Color(0.9843137f, 0.2352941f, 0.3607843f, 1f);

    [SerializeField] private TextMeshProUGUI winTimeText;
    [SerializeField] private TextMeshProUGUI winDifficultyText;

    private class Cell
    {
        public Cell(int x, int y)
        {
            posX = x;
            posY = y;
            isRevealed = false;
            isBomb = false;
            isFlagged = false;
        }

        public int posX;
        public int posY;
        public bool isRevealed;
        public bool isBomb;
        public bool isFlagged;

        public void Reveal()
        {
            if(isBomb == false && isRevealed == false && visualGrid[posX, posY] == 0)
            {
                isRevealed = true;
                RevealNeighbors();
                isFlagged = false;
            }
            else if(isBomb == false && isRevealed == false && visualGrid[posX, posY] != 0)
            {
                isRevealed = true;
                isFlagged = false;
            }
            else if(isBomb == true)
            {
                alive = false;
            }
        }

        private void RevealNeighbors()
        {
            for(int i = 0; i < 9; i += 1)
            {
                try
                {
                    switch(i)
                    {
                        case 0:
                            grid[posX, posY - 1].NeighborReveal();
                            break;
                        case 1:
                            grid[posX - 1, posY - 1].NeighborReveal();
                            break;
                        case 2:
                            grid[posX - 1, posY].NeighborReveal();
                            break;
                        case 3:
                            grid[posX - 1, posY + 1].NeighborReveal();
                            break;
                        case 4:
                            grid[posX, posY + 1].NeighborReveal();
                            break;
                        case 5:
                            grid[posX + 1, posY + 1].NeighborReveal();
                            break;
                        case 6:
                            grid[posX + 1, posY].NeighborReveal();
                            break;
                        case 7:
                            grid[posX + 1, posY - 1].NeighborReveal();
                            break;
                        case 8:
                            grid[posX, posY].NeighborReveal();
                            break;
                    }
                }
                catch { }
            }
        }

        public void NeighborReveal()
        {
            if(isBomb == false && isRevealed == false && visualGrid[posX, posY] == 0)
            {
                isRevealed = true;
                RevealNeighbors();
                isFlagged = false;
            }
            else if(isBomb == false && isRevealed == false && visualGrid[posX, posY] != 0)
            {
                isRevealed = true;
                isFlagged = false;
            }
        }
    }

    private class Policko
    {
        public Policko(GameObject input)
        {
            var child = input.transform.GetChild(0);

            scaler = child.GetComponent<PolickoSpawnAnimation>();
            image = child.GetComponent<Image>();
        }

        public PolickoSpawnAnimation scaler;
        public Image image;
    }

    private void Awake()
    {
        GenerateGrid(3, 1);
        gameState = GameState.Menu;
        StartCoroutine(Focus());
    }

    private void Update()
    {
        if(gameState == GameState.Game)
        {
            UpdateGameGrid();

            timeFromStart += Time.deltaTime;
            var timeString = string.Empty;

            if(timeFromStart < 10)
            {
                timeString = "00" + ((int)timeFromStart).ToString();
            }
            else if(timeFromStart < 100)
            {
                timeString = "0" + ((int)timeFromStart).ToString();
            }
            else if(timeFromStart >= 100)
            {
                timeString = ((int)timeFromStart).ToString();
            }

            timeText.SetText(timeString);
            
            var flagsLeft = mineCount - GetFlaggedCount();
            var flagString = string.Empty;

            if(flagsLeft < 10)
            {
                flagString = "00" + ((int)flagsLeft).ToString();
            }
            else if(flagsLeft < 100)
            {
                flagString = "0" + ((int)flagsLeft).ToString();
            }
            else if(flagsLeft >= 100)
            {
                flagString = ((int)flagsLeft).ToString();
            }

            flagsText.SetText(flagString);
        }

        if(won == false && GetUnrevealedCount() == GetFlaggedCount())
        {
            gameState = GameState.Winbox;

            won = true;
            wonLostText.SetText("YOU WON!");

            var winTimeString = string.Empty;

            timeFromStart = (int)timeFromStart;

            var hodiny = (int)(timeFromStart / 3600);
            var minuty = (int)(timeFromStart / 60 - hodiny * 60);
            var sekundy = timeFromStart - (minuty * 60 + hodiny * 3600);

            if(timeFromStart < 60) winTimeString = "Time: " + sekundy.ToString() + "s"; 
            else if(timeFromStart < 3600) winTimeString = "Time: " + minuty.ToString() + "min " + sekundy.ToString() + "s"; 
            else winTimeString = "Time: " + hodiny.ToString() + "h " + minuty.ToString() + "min " + sekundy.ToString() + "s"; 

            winTimeText.SetText(winTimeString);
            
            if(currentDifficulty == 0) winDifficultyText.SetText("Difficulty: Beginner");
            else if(currentDifficulty == 1) winDifficultyText.SetText("Difficulty: Intermediate");

            wonLostText.color = brightBlue;
            StartCoroutine(ScaleOutPolicka(false));
        }

        if(lost == false && alive == false)
        {
            gameState = GameState.Winbox;

            lost = true;
            winTimeText.SetText(string.Empty);
            winDifficultyText.SetText(string.Empty);
            wonLostText.SetText("YOU LOST.");
            wonLostText.color = brightRed;
            StartCoroutine(ScaleOutPolicka(true));
        }
    }

    private void GenerateGrid(int inputGridSize, int inputMineCount)
    {
        gameState = GameState.Game;

        won = false;
        lost = false;
        minesSpawned = false;
        alive = true;
        timeFromStart = 0f;

        gridSize = inputGridSize;
        mineCount = inputMineCount;
        grid = new Cell[gridSize, gridSize];

        var cellSize = gridLayoutSize / gridSize;
        gridLayout.cellSize = new Vector2(cellSize, cellSize);

        gameGrid = new Policko[gridSize, gridSize];

        for(int i = 0; i < gridSize; i += 1)
        {
            for(int j = 0; j < gridSize; j += 1)
            {
                var instance = Instantiate(polickoPrefab, polickaParent.transform);
                gameGrid[i, j] = new Policko(instance);
                instance.transform.GetChild(0).GetComponent<ClickablePolicko>().pos = new Vector2Int(i, j);
            }
        }

        for(int i = 0; i < gridSize; i += 1)
        {
            for(int j = 0; j < gridSize; j += 1)
            {
                grid[i, j] = new Cell(i, j);
                grid[i, j].posX = i;
                grid[i, j].posY = j;
            }
        }
    }

    private static IEnumerator ScaleInPolicka()
    {
        yield return new WaitForSeconds(0.5f);

        for(int i = 0; i < gridSize; i += 1)
        {
            for(int j = 0; j < gridSize; j += 1)
            {
                gameGrid[i, j].scaler.StartScale(true);
            }

            yield return new WaitForSeconds(0.05f);
        }
    }

    private IEnumerator ScaleOutPolicka(bool wait)
    {
        if(wait == true) yield return new WaitForSeconds(0.5f);

        for(int i = 0; i < gridSize; i += 1)
        {
            for(int j = 0; j < gridSize; j += 1)
            {
                gameGrid[i, j].scaler.StartScale(false);
            }

            yield return new WaitForSeconds(0.05f);
        }

        bgAnim.SetTrigger("End");
        
        yield return new WaitForSeconds(0.35f);

        winBoxAnim.SetTrigger("Open");
    }

    private static void SpawnMines(Vector2Int firstClick)
    {
        minesSpawned = true;

        for(int i = 0; i < mineCount;)
        {
            var randomX = Random.Range(0, gridSize);
            var randomY = Random.Range(0, gridSize);
            var randomVector = new Vector2Int(randomX, randomY);

            if(grid[randomX, randomY].isBomb == false && firstClick != randomVector)
            {
                grid[randomX, randomY].isBomb = true;
                i += 1;
            }
        }

        VisualiseGrid();
    }

    private static void VisualiseGrid()
    {
        visualGrid = new int[gridSize, gridSize];

        for(int i = 0; i < gridSize; i += 1)
        {
            for(int j = 0; j < gridSize; j += 1)
            {
                var count = 0;

                for(int k = 0; k < 9; k += 1)
                {
                    try
                    {
                        switch(k)
                        {
                            case 0:
                                if(grid[i, j].isBomb == true) count += 1;
                                break;
                            case 1:
                                if(grid[i - 1, j - 1].isBomb == true) count += 1;
                                break;
                            case 2:
                                if(grid[i - 1, j].isBomb == true) count += 1;
                                break;
                            case 3:
                                if(grid[i - 1, j + 1].isBomb == true) count += 1;
                                break;
                            case 4:
                                if(grid[i, j + 1].isBomb == true) count += 1;
                                break;
                            case 5:
                                if(grid[i + 1, j + 1].isBomb == true) count += 1;
                                break;
                            case 6:
                                if(grid[i + 1, j].isBomb == true) count += 1;
                                break;
                            case 7:
                                if(grid[i + 1, j - 1].isBomb == true) count += 1;
                                break;
                            case 8:
                                if(grid[i, j - 1].isBomb == true) count += 1;
                                break;
                        }
                    }
                    catch { }
                }

                visualGrid[i, j] = count;
            }
        }
    }

    private void UpdateGameGrid()
    {
        for(int i = 0; i < gridSize; i += 1)
        {
            for(int j = 0; j < gridSize; j += 1)
            {
                if(grid[i, j].isRevealed == false)
                {
                    gameGrid[i, j].image.sprite = sUnrevealed;

                    if(grid[i, j].isFlagged == true)
                    {
                        gameGrid[i, j].image.sprite = sFlag;
                    }

                    if(alive == false)
                    {
                        if(grid[i, j].isBomb == true)
                        {
                            gameGrid[i, j].image.sprite = sBomb;
                        }
                    }
                }
                else if(grid[i, j].isRevealed == true)
                {

                    if(visualGrid[i, j] == 0)
                    {
                        gameGrid[i, j].image.sprite = sRevealed;
                    }
                    else
                    {
                        var number = visualGrid[i, j];

                        switch(number)
                        {
                            case 1:
                                gameGrid[i, j].image.sprite = sOne;
                                break;
                            case 2:
                                gameGrid[i, j].image.sprite = sTwo;
                                break;
                            case 3:
                                gameGrid[i, j].image.sprite = sThree;
                                break;
                            case 4:
                                gameGrid[i, j].image.sprite = sFour;
                                break;    
                            case 5:
                                gameGrid[i, j].image.sprite = sFive;
                                break;                                
                            case 6:
                                gameGrid[i, j].image.sprite = sSix;
                                break;
                            case 7:
                                gameGrid[i, j].image.sprite = sSeven;
                                break;  
                            case 8:
                                gameGrid[i, j].image.sprite = sEight;
                                break;
                            default:
                                throw new System.Exception();
                        }
                    }
                }
            }
        }
    }

    public bool CheckWon()
    {
        var won = true;

        for(int i = 0; i < gridSize; i += 1)
        {
            for(int j = 0; j < gridSize; j += 1)
            {
                if (grid[i, j].isFlagged == true && grid[i, j].isBomb == false) won = false;
                else if (grid[i, j].isFlagged == false && grid[i, j].isBomb == true) won = false;
            }
        }

        return won;
    }

    private static int GetFlaggedCount()
    {
        var count = 0;

        for(int i = 0; i < gridSize; i += 1)
        {
            for(int j = 0; j < gridSize; j += 1)
            {
                if(grid[i, j].isFlagged == true) count += 1;
            }
        }

        return count;
    }

    private int GetUnrevealedCount()
    {
        var count = 0;

        for(int i = 0; i < gridSize; i += 1)
        {
            for(int j = 0; j < gridSize; j += 1)
            {
                if(grid[i, j].isRevealed == false) count += 1;
            }
        }

        return count;
    }

    public static void Click(ClickButton inputClick, Vector2Int inputPos)
    {
        if(alive == false) return;

        if(grid[inputPos.x, inputPos.y].isRevealed == true) return;

        if(inputClick == ClickButton.Left)
        {
            if(grid[inputPos.x, inputPos.y].isFlagged == false) 
            {
                if(minesSpawned == false) SpawnMines(inputPos);

                grid[inputPos.x, inputPos.y].Reveal();
            }
        }
        else if(inputClick == ClickButton.Right)
        {
            if(grid[inputPos.x, inputPos.y].isFlagged == true)
            {
                grid[inputPos.x, inputPos.y].isFlagged = false;
            }
            else 
            {
                if(GetFlaggedCount() < mineCount) grid[inputPos.x, inputPos.y].isFlagged = true;
            }
        }
    }

    public static bool GetAnimateClick(ClickButton inputClick, Vector2Int inputPos)
    {
        if(alive == false) return false;

        if(grid[inputPos.x, inputPos.y].isRevealed == true) return false;

        if(inputClick == ClickButton.Left)
        {
            if(grid[inputPos.x, inputPos.y].isFlagged == false) 
            {
                return true;
            }
        }
        else if(inputClick == ClickButton.Right)
        {
            return true;
        }

        return false;
    }

    public void Reset(int inputDifficulty)
    {
        currentDifficulty = inputDifficulty;
        var gridSize = 0;
        var mineCount = 0;

        if(inputDifficulty == 0)
        {
            gridSize = 9;
            mineCount = 10;
        }
        else if(inputDifficulty == 1)
        {
            gridSize = 16;
            mineCount = 40;
        }

        StartCoroutine(CoReset(gridSize, mineCount));
    }

    private IEnumerator CoReset(int gridSize, int mineCount)
    {   
        if(gameState == GameState.Winbox) winBoxAnim.SetTrigger("Close");

        if(gameState == GameState.Menu) menuAnim.SetTrigger("Game");

        foreach(Transform t in polickaParent.transform)
        {
            Destroy(t.gameObject);
        }
        
        yield return new WaitForSeconds(0.75f);

        GenerateGrid(gridSize, mineCount);
        bgAnim.SetTrigger("Start");
        StartCoroutine(ScaleInPolicka());
    }

    private IEnumerator Focus()
    {
        var focusValue = 0.1f;
        var focusSpeed = 3f;

        DepthOfField depthOfField;
        volume.profile.TryGetSettings(out depthOfField);

        while(focusValue < 10f)
        {
            focusValue += Time.deltaTime * focusSpeed;
            depthOfField.focusDistance.value = focusValue;
            yield return null;
        }

        focusValue = 10f;
        depthOfField.focusDistance.value = focusValue;
    }

    public void ExitApp()
    {
        Application.Quit();
    }

    public void OpenDifficulties()
    {
        menuAnim.SetTrigger("Difficulties");
    }

    public void OpenMenu()
    {
        StartCoroutine(CoOpenMenu());
    }

    private IEnumerator CoOpenMenu()
    {
        winBoxAnim.SetTrigger("Close");

        yield return new WaitForSeconds(0.75f);
        gameState = GameState.Menu;
        menuAnim.SetTrigger("Menu");
    }

    public void PlayAgain()
    {
        Reset(currentDifficulty);
    }
}
