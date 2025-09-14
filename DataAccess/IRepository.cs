using System.Collections.Generic;
using System.Threading.Tasks;
using Pharmacy_Management_Sysytem.Common;

namespace Pharmacy_Management_Sysytem.DataAccess
{
    /// <summary>
    /// Generic repository interface for data access operations
    /// </summary>
    /// <typeparam name="T">The entity type</typeparam>
    public interface IRepository<T> where T : class
    {
        /// <summary>
        /// Gets all entities
        /// </summary>
        /// <returns>Result containing list of entities</returns>
        Result<List<T>> GetAll();

        /// <summary>
        /// Gets an entity by its ID
        /// </summary>
        /// <param name="id">The entity ID</param>
        /// <returns>Result containing the entity</returns>
        Result<T> GetById(int id);

        /// <summary>
        /// Adds a new entity
        /// </summary>
        /// <param name="entity">The entity to add</param>
        /// <returns>Result indicating success or failure</returns>
        Result Add(T entity);

        /// <summary>
        /// Updates an existing entity
        /// </summary>
        /// <param name="entity">The entity to update</param>
        /// <returns>Result indicating success or failure</returns>
        Result Update(T entity);

        /// <summary>
        /// Deletes an entity by its ID
        /// </summary>
        /// <param name="id">The entity ID</param>
        /// <returns>Result indicating success or failure</returns>
        Result Delete(int id);

        /// <summary>
        /// Checks if an entity exists
        /// </summary>
        /// <param name="id">The entity ID</param>
        /// <returns>True if entity exists, false otherwise</returns>
        bool Exists(int id);
    }
}
