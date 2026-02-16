const dbContext = require('./TodoDbContext');
const sql = require('mssql');

/**
 * TodoRepository - Data access layer for Todo entities
 * Provides CRUD operations for Todo items using Entity Framework-like patterns
 */
class TodoRepository {
    constructor() {
        this.dbContext = dbContext;
    }

    /**
     * Get all Todo items with their subtasks
     * @returns {Promise<Array>} Array of Todo items
     */
    async getAll() {
        const query = `
            SELECT
                t.Id,
                t.Text,
                t.DueDate,
                t.Priority,
                t.CreatedAt,
                t.UpdatedAt
            FROM Todos t
            ORDER BY t.CreatedAt DESC
        `;

        try {
            const result = await this.dbContext.query(query);
            return result.recordset || [];
        } catch (error) {
            console.error('Error getting all todos:', error);
            throw error;
        }
    }

    /**
     * Get a Todo item by ID with its subtasks
     * @param {number} id - Todo ID
     * @returns {Promise<Object|null>} Todo item or null if not found
     */
    async getById(id) {
        const query = `
            SELECT
                t.Id,
                t.Text,
                t.DueDate,
                t.Priority,
                t.CreatedAt,
                t.UpdatedAt
            FROM Todos t
            WHERE t.Id = @id
        `;

        try {
            const result = await this.dbContext.query(query, { id });
            return result.recordset[0] || null;
        } catch (error) {
            console.error('Error getting todo by id:', error);
            throw error;
        }
    }

    /**
     * Create a new Todo item
     * @param {Object} todoData - Todo data
     * @param {string} todoData.text - Todo text
     * @param {Date|null} todoData.dueDate - Due date
     * @param {string} todoData.priority - Priority level (High, Medium, Low)
     * @returns {Promise<Object>} Created Todo item
     */
    async create(todoData) {
        const { text, dueDate = null, priority = 'Medium' } = todoData;
        const now = this.dbContext.getCurrentTimestamp();

        const query = `
            INSERT INTO Todos (Text, DueDate, Priority, CreatedAt, UpdatedAt)
            OUTPUT INSERTED.*
            VALUES (@text, @dueDate, @priority, @createdAt, @updatedAt)
        `;

        const parameters = {
            text,
            dueDate,
            priority,
            createdAt: now,
            updatedAt: now
        };

        try {
            const result = await this.dbContext.query(query, parameters);
            return result.recordset[0];
        } catch (error) {
            console.error('Error creating todo:', error);
            throw error;
        }
    }

    /**
     * Update an existing Todo item
     * @param {number} id - Todo ID
     * @param {Object} updateData - Data to update
     * @param {string} [updateData.text] - Todo text
     * @param {Date|null} [updateData.dueDate] - Due date
     * @param {string} [updateData.priority] - Priority level
     * @returns {Promise<Object|null>} Updated Todo item or null if not found
     */
    async update(id, updateData) {
        const { text, dueDate, priority } = updateData;
        const updatedAt = this.dbContext.getCurrentTimestamp();

        // Build dynamic query based on provided fields
        const updateFields = [];
        const parameters = { id, updatedAt };

        if (text !== undefined) {
            updateFields.push('Text = @text');
            parameters.text = text;
        }
        if (dueDate !== undefined) {
            updateFields.push('DueDate = @dueDate');
            parameters.dueDate = dueDate;
        }
        if (priority !== undefined) {
            updateFields.push('Priority = @priority');
            parameters.priority = priority;
        }

        if (updateFields.length === 0) {
            // No fields to update, just return the existing record
            return await this.getById(id);
        }

        updateFields.push('UpdatedAt = @updatedAt');

        const query = `
            UPDATE Todos
            SET ${updateFields.join(', ')}
            OUTPUT INSERTED.*
            WHERE Id = @id
        `;

        try {
            const result = await this.dbContext.query(query, parameters);
            return result.recordset[0] || null;
        } catch (error) {
            console.error('Error updating todo:', error);
            throw error;
        }
    }

    /**
     * Delete a Todo item and all its subtasks
     * @param {number} id - Todo ID
     * @returns {Promise<boolean>} True if deleted, false if not found
     */
    async delete(id) {
        const query = `
            DELETE FROM Todos
            WHERE Id = @id
        `;

        try {
            const result = await this.dbContext.query(query, { id });
            return result.rowsAffected[0] > 0;
        } catch (error) {
            console.error('Error deleting todo:', error);
            throw error;
        }
    }

    /**
     * Check if a Todo item exists
     * @param {number} id - Todo ID
     * @returns {Promise<boolean>} True if exists, false otherwise
     */
    async exists(id) {
        const query = `
            SELECT COUNT(*) as count
            FROM Todos
            WHERE Id = @id
        `;

        try {
            const result = await this.dbContext.query(query, { id });
            return result.recordset[0].count > 0;
        } catch (error) {
            console.error('Error checking if todo exists:', error);
            throw error;
        }
    }

    /**
     * Get todos by priority
     * @param {string} priority - Priority level (High, Medium, Low)
     * @returns {Promise<Array>} Array of Todo items
     */
    async getByPriority(priority) {
        const query = `
            SELECT
                t.Id,
                t.Text,
                t.DueDate,
                t.Priority,
                t.CreatedAt,
                t.UpdatedAt
            FROM Todos t
            WHERE t.Priority = @priority
            ORDER BY t.CreatedAt DESC
        `;

        try {
            const result = await this.dbContext.query(query, { priority });
            return result.recordset || [];
        } catch (error) {
            console.error('Error getting todos by priority:', error);
            throw error;
        }
    }

    /**
     * Get overdue todos (past due date)
     * @returns {Promise<Array>} Array of overdue Todo items
     */
    async getOverdue() {
        const query = `
            SELECT
                t.Id,
                t.Text,
                t.DueDate,
                t.Priority,
                t.CreatedAt,
                t.UpdatedAt
            FROM Todos t
            WHERE t.DueDate IS NOT NULL
            AND t.DueDate < GETUTCDATE()
            ORDER BY t.DueDate ASC
        `;

        try {
            const result = await this.dbContext.query(query);
            return result.recordset || [];
        } catch (error) {
            console.error('Error getting overdue todos:', error);
            throw error;
        }
    }

    /**
     * Begin a database transaction for repository operations
     * @returns {Promise<Transaction>} Database transaction
     */
    async beginTransaction() {
        return await this.dbContext.beginTransaction();
    }
}

module.exports = TodoRepository;