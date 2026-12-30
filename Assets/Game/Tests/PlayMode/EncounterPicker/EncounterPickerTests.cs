using System.Collections;
using System.Linq;
using Game.Combat.Controller;
using Game.Data;
using Game.EncounterPicker.Controller;
using Game.Interface.Controller;
using Game.Interface.View;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Game.EncounterPicker.PlayTests
{
    /// <summary>The picker shows each Encounter, starts it in the Combat scene and is come back to.</summary>
    public class EncounterPickerTests
    {
        private EncounterPickerController encounterPickerController;

        [UnitySetUp]
        public IEnumerator LoadScene()
        {
            FightRequest.Take();
            yield return Load("EncounterPicker");
            encounterPickerController = Object.FindFirstObjectByType<EncounterPickerController>();
            encounterPickerController.ChooseLimit(MonsterLimitChoice.Usual);
            encounterPickerController.Pick(0);
        }

        /// <summary>The last input is remembered between scenes, so other tests would get it.</summary>
        [TearDown]
        public void RestoreInput() => new InputDeviceTracker().Use(InputDeviceType.Mouse);

        [UnityTest]
        public IEnumerator ButtonsAreNamedForKeyboardAndGamepadOnly()
        {
            encounterPickerController.BackSceneName = "Combat";
            var view = encounterPickerController.EncounterPickerView;

            encounterPickerController.UseInputDevice(InputDeviceType.Keyboard);
            Assert.That(view.ShownHints, Is.EqualTo(new[] { "Esc", "Q", "E", "Enter" }));
            encounterPickerController.UseInputDevice(InputDeviceType.Gamepad);
            Assert.That(view.ShownHints, Is.EqualTo(new[] { "B", "LB", "RB", "A" }));

            encounterPickerController.BackSceneName = "";
            Assert.That(view.ShownHints, Is.EqualTo(new[] { "LB", "RB", "A" }));

            foreach (var inputDeviceType in new[] { InputDeviceType.Mouse, InputDeviceType.Touch })
            {
                encounterPickerController.UseInputDevice(inputDeviceType);
                Assert.That(view.ShownHints, Is.Empty, inputDeviceType.ToString());
            }

            yield break;
        }

        [UnityTest]
        public IEnumerator EveryEncounterIsListedAndShownWithoutStartingATurn()
        {
            var encounterDefinitions = GameDatabase.Load().encounters;
            var view = encounterPickerController.EncounterPickerView;
            Assert.That(view.EntryCount, Is.EqualTo(encounterDefinitions.Length));

            for (var index = 0; index < view.EntryCount; index++)
            {
                encounterPickerController.Pick(index);
                yield return null;

                var picked = encounterPickerController.Picked;
                var isLeader = picked.encounterType == EncounterType.Leader;
                var preview = encounterPickerController.Preview;
                Assert.That(view.PickedName, Is.EqualTo(picked.displayName), picked.id);
                Assert.That(preview.Pieces.Count, Is.EqualTo(picked.monsters.Length + (isLeader ? 1 : 0)), picked.id);
                Assert.That(preview.TurnOrder.Round, Is.Zero, picked.id);
                Assert.That(view.LimitText(MonsterLimitChoice.Usual),
                    Does.Contain($"Usual: {picked.playerMonsterLimit}"), picked.id);
            }
        }

        [UnityTest]
        public IEnumerator BackIsHiddenWhileThereIsNoSceneToGoBackTo()
        {
            var view = encounterPickerController.EncounterPickerView;
            encounterPickerController.BackSceneName = "";
            Assert.That(view.IsBackShown, Is.False);

            encounterPickerController.BackSceneName = "Combat";
            Assert.That(view.IsBackShown, Is.True);
            encounterPickerController.GoBack();
            yield return null;
            yield return null;

            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("Combat"));
        }

        [UnityTest]
        public IEnumerator LeavingAFightReturnsWithTheSameChoices()
        {
            yield return StartSecondEncounterWithTheMostMonsters();
            var combatSceneController = Object.FindFirstObjectByType<CombatSceneController>();
            var combatHudController = Object.FindFirstObjectByType<CombatHudController>();
            var encounter = combatSceneController.Encounter;
            Assert.That(encounter.MonsterLimit, Is.EqualTo(encounter.Settings.monstersOnGridAtEnd));

            combatHudController.PressBack();
            Assert.That(combatHudController.IsAskingToLeave, Is.True);
            combatHudController.KeepFighting();
            Assert.That(combatHudController.IsAskingToLeave, Is.False);
            Assert.That(combatSceneController.Encounter, Is.SameAs(encounter));

            combatSceneController.GoBack();
            yield return null;
            yield return null;
            var picker = Object.FindFirstObjectByType<EncounterPickerController>();
            Assert.That(picker.PickedIndex, Is.EqualTo(1));
            Assert.That(picker.MonsterLimitChoice, Is.EqualTo(MonsterLimitChoice.Most));
        }

        [UnityTest]
        public IEnumerator PlayAgainKeepsTheLimit()
        {
            yield return StartSecondEncounterWithTheMostMonsters();
            var combatSceneController = Object.FindFirstObjectByType<CombatSceneController>();
            var encounter = combatSceneController.Encounter;

            combatSceneController.Restart();

            Assert.That(combatSceneController.Encounter, Is.Not.SameAs(encounter));
            Assert.That(combatSceneController.Encounter.MonsterLimit, Is.EqualTo(encounter.MonsterLimit));
        }

        [UnityTest]
        public IEnumerator TheCombatSceneAloneHasNoWayBack()
        {
            yield return Load("Combat");
            var combatHudController = Object.FindFirstObjectByType<CombatHudController>();

            Assert.That(Object.FindFirstObjectByType<CombatSceneController>().CanGoBack, Is.False);
            Assert.That(combatHudController.CombatHudView.LeaveFightView.IsBackShown, Is.False);
            combatHudController.PressBack();
            Assert.That(combatHudController.IsAskingToLeave, Is.False);
        }

        [Test]
        public void NoCombatAssemblyRefersToThePicker()
        {
            var references = System.AppDomain.CurrentDomain.GetAssemblies()
                .Where(assembly => assembly.GetName().Name.StartsWith("Game.Combat")
                                   && !assembly.GetName().Name.EndsWith("Tests"))
                .SelectMany(assembly => assembly.GetReferencedAssemblies());

            Assert.That(references.Where(reference => reference.Name.StartsWith("Game.EncounterPicker")), Is.Empty);
        }

        private IEnumerator StartSecondEncounterWithTheMostMonsters()
        {
            encounterPickerController.Pick(1);
            encounterPickerController.ChooseLimit(MonsterLimitChoice.Most);
            encounterPickerController.StartFight();
            yield return null;
            yield return null;
        }

        private static IEnumerator Load(string sceneName)
        {
            yield return SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
            yield return null;
        }
    }
}
