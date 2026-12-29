using System.Collections;
using System.IO;
using Game.Combat.Controller;
using Game.Data;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace Game.Combat.PlayTests
{
    /// <summary>
    /// Saves a picture of each line-up to ClaudeTests/, board and badges together. Run it by name; it needs a
    /// graphics device, so leave out -nographics.
    /// </summary>
    public class CombatScreenshotTests
    {
        [UnityTest, Explicit]
        public IEnumerator SaveAPictureOfEachLineUp()
        {
            yield return SceneManager.LoadSceneAsync("Combat", LoadSceneMode.Single);
            yield return null;
            var controller = Object.FindFirstObjectByType<CombatSceneController>();
            var boardCamera = controller.CombatView.BoardCamera.Camera;
            var panelSettings = Object.FindFirstObjectByType<UIDocument>().panelSettings;
            var picture = new RenderTexture(1920, 1080, 24);
            boardCamera.targetTexture = picture;
            panelSettings.targetTexture = picture;
            Directory.CreateDirectory("ClaudeTests");
            try
            {
                foreach (var lineUp in GameDatabase.Load().encounters)
                {
                    controller.StartLineUp(lineUp);
                    yield return null;
                    var combatHudController = Object.FindFirstObjectByType<CombatHudController>();
                    combatHudController.TryPerform(new PlaceHeroAction(new Vector2Int(4, 1)));
                    while (combatHudController.IsPlayingTurns)
                        yield return null;
                    for (var frame = 0; frame < 5; frame++)
                        yield return null;

                    RenderTexture.active = picture;
                    var pixels = new Texture2D(picture.width, picture.height, TextureFormat.RGB24, false);
                    pixels.ReadPixels(new Rect(0, 0, picture.width, picture.height), 0, 0);
                    pixels.Apply();
                    RenderTexture.active = null;
                    File.WriteAllBytes($"ClaudeTests/combat-{lineUp.id}.png", pixels.EncodeToPNG());
                    Object.Destroy(pixels);
                }
            }
            finally
            {
                boardCamera.targetTexture = null;
                panelSettings.targetTexture = null;
            }
        }
    }
}
