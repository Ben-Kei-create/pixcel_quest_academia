
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CreateTitleUI
{
    [MenuItem("Tools/Create Title UI")]
    public static void Create()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/TitleScene.unity");

        GameObject canvasObject = new GameObject("Canvas");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObject.AddComponent<CanvasScaler>();
        canvasObject.AddComponent<GraphicRaycaster>();

        GameObject titleObject = new GameObject("TitleText");
        titleObject.transform.SetParent(canvasObject.transform);
        TextMeshProUGUI titleText = titleObject.AddComponent<TextMeshProUGUI>();
        titleText.text = "Pixel Quest Academia";
        titleText.fontSize = 50;
        titleText.alignment = TextAlignmentOptions.Center;
        titleText.rectTransform.localPosition = new Vector3(0, 100, 0);

        GameObject buttonObject = new GameObject("StartButton");
        buttonObject.transform.SetParent(canvasObject.transform);
        buttonObject.AddComponent<Image>();
        Button button = buttonObject.AddComponent<Button>();
        button.targetGraphic = buttonObject.GetComponent<Image>();
        buttonObject.GetComponent<RectTransform>().localPosition = new Vector3(0, -50, 0);

        GameObject buttonTextObject = new GameObject("ButtonText");
        buttonTextObject.transform.SetParent(buttonObject.transform);
        TextMeshProUGUI buttonText = buttonTextObject.AddComponent<TextMeshProUGUI>();
        buttonText.text = "Start";
        buttonText.fontSize = 30;
        buttonText.color = Color.black;
        buttonText.alignment = TextAlignmentOptions.Center;

        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
    }
}
