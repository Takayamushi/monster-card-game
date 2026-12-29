using System;
using UnityEngine;

namespace Game.Settings
{
    /// <summary>The player's choices, kept after the game closes. A change is saved at once.</summary>
    public static class PlayerPreferences
    {
        public const string AnimationSpeedKey = "settings.animationSpeed";

        /// <summary>A choice was changed.</summary>
        public static event Action Changed;

        /// <summary>A saved value that is no speed counts as normal.</summary>
        public static AnimationSpeed AnimationSpeed
        {
            get
            {
                var savedSpeed = (AnimationSpeed)PlayerPrefs.GetInt(AnimationSpeedKey, (int)AnimationSpeed.Normal);
                return Enum.IsDefined(typeof(AnimationSpeed), savedSpeed) ? savedSpeed : AnimationSpeed.Normal;
            }
            set
            {
                if (value == AnimationSpeed)
                    return;
                PlayerPrefs.SetInt(AnimationSpeedKey, (int)value);
                PlayerPrefs.Save();
                Changed?.Invoke();
            }
        }
    }
}
