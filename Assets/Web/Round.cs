using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// One round on the web: opens on the game, waits for the first move, and ends on the page's own card.
public class Round : MonoBehaviour
{
    static Round now; static bool seen;
    bool over;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin() => SceneManager.sceneLoaded += (scene, mode) =>
    {
        if (scene.name != "Playing") return;
        now = new GameObject("Game").AddComponent<Round>();   // the page calls it by this name
        Aim.Reset();
    };

    /// The machine is already running when it comes into view: three seconds of it go by unseen and unheard, then it holds still for the first move,
    /// with the score, the clock and the batteries as they are at the start.
    IEnumerator Start()
    {
        if (seen) { gameObject.AddComponent<Aim>(); Web.Wait(); Web.Go(); yield break; }   // Play again means straight away
        seen = true;
        AudioListener.pause = true;
        Web.Speed = 5;
        for (float t = 0; t < 3; t += Time.deltaTime) yield return null;
        Web.Speed = 1;
        Web.Wait();
        var m = Main.main; var p = PlayerController.playercontroller;
        m.Points = m.DefaultMarblesCollected = m.RedMarblesCollected = m.GoldMarblesCollected = m.DefaultMarblesCollectedAtPointOfComboBroken = m.ComboCount = 0;
        p.TimeAlive = p.TimeAlivePointRedeemer = 0; p.PlayerHealth = 3;
        gameObject.AddComponent<Aim>();
        AudioListener.pause = false;
        yield return null;
        yield return null;
        Web.Ready();
    }

    public static void Over() { if (now && !now.over) { now.over = true; now.StartCoroutine(now.Tell()); } }

    IEnumerator Tell()
    {
        int score = Main.main.Points, best = PlayerPrefs.GetInt("Highscore");
        if (score > best) { PlayerPrefs.SetInt("Highscore", score); PlayerPrefs.Save(); }
        yield return new WaitForSecondsRealtime(.8f);
        string note = score > best && best > 0 ? "Your best yet" : best > 0 ? $"Your best is {best:N0}" : "";
        Web.Say("over", JsonUtility.ToJson(new End { title = "Game over", score = score.ToString("N0"), note = note }));
    }
    [Serializable] class End { public string title, score, note; }

    [UnityEngine.Scripting.Preserve] public void Again() => SceneManager.LoadScene("Playing");
}
