using System;
using System.Collections.Generic;
using System.Linq;

namespace MeinMemory
{
    public static class MemoryDeck
    {
        private static readonly string[] DefaultImages = new[] {
            "memory-images/sample-01.svg",
            "memory-images/sample-02.svg",
            "memory-images/sample-03.svg",
            "memory-images/sample-04.svg",
            "memory-images/sample-05.svg",
            "memory-images/sample-06.svg",
            "memory-images/sample-07.svg",
            "memory-images/sample-08.svg",
            "memory-images/sample-09.svg",
            "memory-images/sample-10.svg"
        };

        public static List<CardModel> CreateDeck(int cols, int rows)
        {
            var pairCount = (cols * rows) / 2;
            var selected = DefaultImages.Take(pairCount).ToArray();
            var cards = new List<CardModel>();
            for (int i = 0; i < pairCount; i++)
            {
                var img = selected[i];
                cards.Add(new CardModel { ImageKey = img, ImageUrl = "/" + img });
                cards.Add(new CardModel { ImageKey = img, ImageUrl = "/" + img });
            }
            // shuffle
            var rnd = new Random();
            cards = cards.OrderBy(_ => rnd.Next()).ToList();
            return cards;
        }
    }
}
