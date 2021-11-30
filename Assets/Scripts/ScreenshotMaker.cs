using System.Collections;
using System.Collections.Generic;
using System;
using System.IO;
using UnityEngine;

public class ScreenshotMaker : MonoBehaviour
{
    [SerializeField] private KeyCode m_Key = KeyCode.F;
    [SerializeField] private Vector2Int size = Vector2Int.zero;
    
    private RenderTexture renderTexture = null;
    private Texture2D screenshot = null;

    private Camera cam = null;
    private Canvas canvas = null;

    private void Start()
    {
        cam = Camera.main;

        canvas = FindObjectOfType<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.worldCamera = cam;
        canvas.sortingOrder = 146;

        renderTexture = new RenderTexture(size.x, size.y, 24);
        screenshot = new Texture2D(renderTexture.width, renderTexture.height);
    }

    private void Update()
    {
        if (Input.GetKeyDown(m_Key))
        {
            StartCoroutine(Routine());
        }
    }

    private IEnumerator Routine()
    {
        yield return new WaitForEndOfFrame();

        cam.targetTexture = renderTexture;
        cam.Render();

        //Graphics.CopyTexture(renderTexture, screenshot);

        RenderTexture.active = renderTexture;
        Rect rect = new Rect(0, 0, screenshot.width, screenshot.height);
        screenshot.ReadPixels(rect, 0, 0);
        screenshot.Apply();

        RenderTexture.active = null;
        cam.targetTexture = null;

        string fileName = DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + ".jpg";
        string path = Application.isEditor ? Application.dataPath : Application.persistentDataPath;
        string folder = Path.Combine(path, "Save", "Images");
        if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

        string savePath = Path.Combine(folder, fileName);
        File.WriteAllBytes(savePath, screenshot.EncodeToJPG());
    }
}