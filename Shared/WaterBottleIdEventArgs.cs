using System;

namespace Shared
{
    /// <summary>
    /// Аргументы события, содержащие идентификатор бутылки воды.
    /// </summary>
    public class WaterBottleIdEventArgs : EventArgs
    {
        /// <summary>Создать аргументы события с идентификатором бутылки.</summary>
        /// <param name="id">Идентификатор бутылки.</param>
        public WaterBottleIdEventArgs(string id)
        {
            Id = id ?? string.Empty;
        }

        /// <summary>Идентификатор бутылки.</summary>
        public string Id { get; }
    }
}
