
using SharpNeat.Network;
using System;

namespace SharpNeat.Genomes.Neat
{
    [Serializable]
    /// <summary>
    /// A gene that represents a single connection between neurons in NEAT.
    /// </summary>
    public class StaticGene
    {
        double _weight;

        /// <summary>
        /// Used by the connection mutation routine to flag mutated connections so that they aren't
        /// mutated more than once.
        /// </summary>
        bool _isMutated = false;

        #region Constructor

        /// <summary>
        /// Copy constructor.
        /// </summary>
        public StaticGene(StaticGene copyFrom)
        {
            _weight = copyFrom._weight;
        }

        /// <summary>
        /// Construct a new StaticGene with the specified source and target neurons and connection weight.
        /// </summary>
        public StaticGene(double weight)
        {
            _weight = weight;
        }

        public StaticGene()
        { }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the gene's connection weight.
        /// </summary>
        public double Weight
        {
            get { return _weight; }
            set { _weight = value; }
        }

        /// <summary>
        /// Gets or sets a value indicating whether this gene has been mutated. This allows the mutation routine to avoid mutating
        /// genes it has already operated on. These flags are reset for all Connection genes within a NeatGenome on exiting
        /// the mutation routine.
        /// </summary>
        public bool IsMutated
        {
            get { return _isMutated; }
            set { _isMutated = value; }
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Creates a copy of the current gene. Virtual method that can be overriden by sub-types.
        /// </summary>
        public virtual StaticGene CreateCopy()
        {
            return new StaticGene(this);
        }

        #endregion
    }
}
