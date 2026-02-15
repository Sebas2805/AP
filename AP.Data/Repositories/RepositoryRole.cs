using AdvancedProgramming.Data.Repositories;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AP.Data.Repositories
{
    /// <summary>
    /// Generic repository interface that defines the contract for data access operations.
    /// </summary>
    /// <typeparam name="T">The entity type that this repository manages</typeparam>
    public interface IRepositoryRole : IRepositoryBase<Role>
    {
    }

    /// <summary>
    /// Generic repository base class that provides common data access operations for entities.
    /// Implements the Repository pattern to encapsulate data access logic.
    /// </summary>
    /// <typeparam name="T">The entity type that this repository manages</typeparam>
    public class RepositoryRole : IRepositoryBase<Role>, IRepositoryRole
    {
        /// <summary>
        /// Initializes a new instance of the RepositoryBase class.
        /// </summary>
        public RepositoryRole() : base()
        {
        }
    }
}
