public static class GameRule
{
    #region const 변수

    public const int MainSceneCols = 20;
    public const int MainSceneRows = 10;

    #endregion

    #region static 변수

    public static readonly int MainSceneAppleCount = MainSceneCols * MainSceneRows;

    public static int GameSceneDefaultCols = 20;
    public static int GameSceneDefaultRows = 10;
    public static int GameSceneColRowModCols = 20;
    public static int GameSceneColRowModRows = 10;
    public static int GameSceneColRowModMaxCols = 30;
    public static int GameSceneColRowModMaxRows = 20;
    public static int TargetNumber = 10;
    public static int GameTime = 120;
    public static float AppleSpacingRatio = 0.05f;
    public static int TimeAttackTargetNumber = 100;


    public static int CurrentCols { get; private set; } = GameSceneDefaultCols;
    public static int CurrentRows { get; private set; } = GameSceneDefaultRows;
    public static int CurrentAppleCount => CurrentCols * CurrentRows;


    public static void SetBoardSize(EGameMode gameMode)
    {
        bool isColRow = gameMode == EGameMode.COLROW;

        CurrentCols = isColRow ? GameSceneColRowModCols : GameSceneDefaultCols;
        CurrentRows = isColRow ? GameSceneColRowModRows : GameSceneDefaultRows;
    }

    #endregion
}
