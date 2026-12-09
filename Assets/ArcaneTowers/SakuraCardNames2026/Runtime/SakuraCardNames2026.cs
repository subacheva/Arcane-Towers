using UnityEngine;

// Card captions only. No modifications to battle logic, costs, or deck order.
public static class SakuraCardNames2026
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Rename()
    {
        if (ArcaneGame.Names != null && ArcaneGame.Names.Length >= 2)
        {
            ArcaneGame.Names[0] = "САМУРАЙ";
            ArcaneGame.Names[1] = "ЛУЧНИЦЯ";
        }
    }
}
