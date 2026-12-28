using System;
using System.Collections.Generic;
using System.Text;

namespace KuntaHoraData
{
    /// <summary>
    /// Represents a commodity.
    /// </summary>
    public class Commodity
    {
        /// <summary>
        /// Gets or sets the value of the commodity.
        /// </summary>
        public int Value { get; set; }
        
        /// <summary>
        /// Gets or sets a value that determines if the build action for this commodity is locked.
        /// </summary>
        public bool Locked { get; set; }

        /// <summary>
        /// Gets or sets a value that determines if the town builds the building.
        /// </summary>
        public bool ForceBuilding { get; set; }
    }
}
