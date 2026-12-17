using UnityEngine;

public sealed class SimpleEndScreen : MonoBehaviour
{
    private GUIStyle titleStyle;
    private GUIStyle messageStyle;

    private void OnGUI()
    {
        if (titleStyle == null)
            CreateStyles();

        float titleHeight = Mathf.Max(70f, Screen.height * 0.12f);
        float titleY = Screen.height * 0.38f;

        GUI.Label(
            new Rect(0f, titleY, Screen.width, titleHeight),
            "GAME COMPLETED!",
            titleStyle);

        GUI.Label(
            new Rect(0f, titleY + titleHeight, Screen.width, 50f),
            "Thank you for playing",
            messageStyle);

        GUI.Label(
            new Rect(0f, titleY + titleHeight + 45f, Screen.width, 50f),
            "Created by Chen Weiss",
            messageStyle);
    }

    private void CreateStyles()
    {
        titleStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = Mathf.Clamp(Screen.height / 10, 42, 96),
            fontStyle = FontStyle.Bold
        };
        titleStyle.normal.textColor = Color.white;

        messageStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = Mathf.Clamp(Screen.height / 28, 20, 40)
        };
        messageStyle.normal.textColor = new Color(0.9f, 0.95f, 1f);
    }
}
