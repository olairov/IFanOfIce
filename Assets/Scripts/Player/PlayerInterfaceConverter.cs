using UnityEngine;

public static class PlayerInterfaceConverter
{
    /// <summary>
    /// Converts a MonoBehaviour (serializable) that should implement the interface
    /// IPlayer into its IPlayer interface (non serializable) for scripts to use.
    /// </summary>
    /// <param name="playerScript">The MonoBehaviour that should implement IPlayer</param>
    /// <returns>The given script's IPlayer interface.</returns>
    public static IPlayer ConvertToInterface(MonoBehaviour playerScript)
    {
        // Check if the MonoBehaviour does NOT implement IPlayer
        if (playerScript != null &&
        playerScript is not IPlayer)
        {
            Debug.LogError($"{playerScript.name} must implement the interface IPlayer");
            // If it doesn't, return null.
            return null;
        }

        // If it does, return its interface.
        return playerScript as IPlayer;
    }
}
