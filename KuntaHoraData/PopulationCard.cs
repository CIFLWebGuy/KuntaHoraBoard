using System;
using System.Collections.Generic;
using System.Text;

namespace KuntaHoraData
{
    /// <summary>
    /// Represents a population card.
    /// </summary>
    public class PopulationCard
    {
        private Commodity[] lumber;
        private Commodity[] groceries;
        private Commodity[] taverns;

        /// <summary>
        /// Gets or sets the city's population.
        /// </summary>
        public int TotalPopulation { get; set; }

        /// <summary>
        /// Gets the lumber values.
        /// </summary>
        public Commodity[] Lumber { get => lumber; }

        /// <summary>
        /// Gets the grocery values.
        /// </summary>
        public Commodity[] Groceries { get => groceries; }

        /// <summary>
        /// Gets the tavern values.
        /// </summary>
        public Commodity[] Taverns { get => taverns; }

        /// <summary>
        /// Initalizes an instance of the <see cref="PopulationCard"/> class.
        /// </summary>
        public PopulationCard()
        {
            lumber = new Commodity[5];
            groceries = new Commodity[5];
            taverns = new Commodity[5];

            for(int i = 0; i < 5; i++)
            {
                lumber[i] = new Commodity();
                groceries[i] = new Commodity();
                taverns[i] = new Commodity();
            }
        }
    }
}
