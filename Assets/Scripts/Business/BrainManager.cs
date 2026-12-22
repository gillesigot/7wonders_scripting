using static AIManager;

public class BrainManager 
{
    // The player the brain is thinking for.
    private Player Player { get; set; }
    // Reference to the game manager.
    private GameManager GM { get; set; }

    public BrainManager(Player p, GameManager g)
    {
        this.Player = p;
        this.GM = g;
    }

    public Choice GetChoice()
    {
        Choice choice = new Choice()
        {
            Action = Action.DISCARD,
            CardToPlay = this.Player.Hand[0]
        };

        // TODO: add thinking

        return choice;
    }

    #region Knowledge

    // TODO: All precomputed values used for advanced thinking

    #endregion
}
