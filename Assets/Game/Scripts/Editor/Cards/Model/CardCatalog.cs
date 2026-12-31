using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Game.Data;
using Game.Data.Editor;
using UnityEditor;
using UnityEngine;

namespace Game.Cards.Editor
{
    /// <summary>Every card and effect, their IDs, and the game's card lists.</summary>
    public class CardCatalog
    {
        public readonly string Root;

        public CardCatalog(string root = GameDataImport.DataFolder)
        {
            Root = root;
            Reload();
        }

        public List<CardDefinition> Cards { get; private set; }

        public List<CardEffectDefinition> Effects { get; private set; }

        public Dictionary<string, CardAbilityScript> AbilityScripts { get; private set; }

        public GameDatabase Database { get; private set; }

        public void Reload()
        {
            Cards = CardAssets.Cards(Root);
            Effects = CardAssets.Effects(Root);
            AbilityScripts = CardAssets.AbilityScripts(Root);
            Database = AssetDatabase.LoadAssetAtPath<GameDatabase>(
                $"{Root}/Resources/{GameDatabase.ResourceName}.asset");
        }

        public static string Prefix(CardType cardType) => cardType switch
        {
            CardType.Monster => "MON",
            CardType.Equipment => "EQP",
            _ => "ABL"
        };

        public string NextCardId(CardType cardType) =>
            NextId(Prefix(cardType), Cards.Where(card => card.CardType == cardType).Select(card => card.id));

        public string NextEffectId() => NextId("EFF", Effects.Select(effect => effect.id));

        /// <summary>The most copies a deck may have of this card.</summary>
        public int CopyLimit(CardType cardType) => cardType switch
        {
            CardType.Monster => Database.settings.copiesOfEachMonster,
            CardType.Equipment => Database.settings.copiesOfEachEquipment,
            _ => Database.settings.copiesOfEachAbility
        };

        /// <summary>
        /// Builds a card's abilities and balance points again after a change, and keeps its file name in step.
        /// Nothing is marked as changed when the card was already up to date.
        /// </summary>
        public void Refresh(CardDefinition card)
        {
            var before = OwnedSubAssets.Snapshot(card);
            if (card is MonsterCard monster)
            {
                monster.balancePoints = MonsterBalance.Points(monster, Database.settings);
            }

            CardAbilityAssets.Rebuild(card, AbilityScripts);
            // An undo takes an added ability off the card, which leaves it in the file.
            if (OwnedSubAssets.Snapshot(card) != before
                || OwnedSubAssets.With(card).Any(owned => !AssetDatabase.Contains(owned))
                || OwnedSubAssets.HasUnused(card))
            {
                OwnedSubAssets.Save(card);
                EditorUtility.SetDirty(card);
            }

            MatchFileName(card);
        }

        public void RefreshCardsUsing(CardEffectDefinition effect)
        {
            foreach (var card in Cards.Where(card => card.effects.Any(entry => entry.effect == effect)))
            {
                Refresh(card);
            }
        }

        /// <summary>Puts the cards there are now into the game's card lists.</summary>
        public void ListCards()
        {
            CardAssets.List(Database, Cards);
            EditorUtility.SetDirty(Database);
        }

        public static string FileName(DataDefinition definition) => string.Concat(
            $"{definition.id} {definition.displayName}".Split(Path.GetInvalidFileNameChars())).Trim();

        public static void MatchFileName(DataDefinition definition)
        {
            var path = AssetDatabase.GetAssetPath(definition);
            var fileName = FileName(definition);
            if (path != "" && Path.GetFileNameWithoutExtension(path) != fileName)
            {
                AssetDatabase.RenameAsset(path, fileName);
            }
        }

        private static string NextId(string prefix, IEnumerable<string> ids)
        {
            var highest = ids.Select(id => Regex.Match(id ?? "", "[0-9]+$"))
                .Where(match => match.Success)
                .Select(match => int.Parse(match.Value))
                .DefaultIfEmpty(0)
                .Max();
            return $"{prefix}-{highest + 1:D3}";
        }
    }
}
