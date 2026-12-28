using System;
using System.Collections.Generic;
using System.Text;

namespace KuntaHoraData
{
    /// <summary>
    /// Represents a production card.
    /// </summary>
    public class ProductionCard
    {
        private Commodity[] ore;
        private Commodity[] silver;
        private Commodity[] permits;

        /// <summary>
        /// Gets or sets the total production.
        /// </summary>
        public int TotalProduction { get; set; }

        /// <summary>
        /// Gets the ore values.
        /// </summary>
        public Commodity[] Ore { get => ore; }

        /// <summary>
        /// Gets the silver values.
        /// </summary>
        public Commodity[] Silver {  get => silver; }

        /// <summary>
        /// Gets the permit values.
        /// </summary>
        public Commodity[] Permits { get => permits; }

        /// <summary>
        /// Initalizes an instance of the <see cref="ProductionCard"/> class.
        /// </summary>
        public ProductionCard()
        {
            ore = new Commodity[5];
            silver = new Commodity[5];
            permits = new Commodity[5];

            for(int i = 0;  i < 5; i++)
            {
                ore[i] = new Commodity();
                silver[i] = new Commodity();
                permits[i] = new Commodity();
            }
        }
    }
}
