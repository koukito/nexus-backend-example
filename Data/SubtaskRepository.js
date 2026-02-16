const dbContext = require('./TodoDbContext');
const sql = require('mssql');

/**
 * SubtaskRepository - Data access layer for Subtask entities
 * Provides CRUD operations for Subtask items with proper ordering support
 */
class SubtaskRepository {
    constructor() {
        this.dbContext = dbContext;
    }

    /**
     * Get all subtasks for a specific Todo item
     * @param {number} todoId - Todo ID
     * @returns {Promise<Array>} Array of Subtask items ordered by Order field
     */
    async getByTodoId(todoId) {
        const query = `
            SELECT
                s.Id,
                s.TodoId,
                s.Text,
                s.Complete,
                s.[Order],
                s.CreatedAt,
                s.UpdatedAt
            FROM Subtasks s
            WHERE s.TodoId = @todoId
            ORDER BY s.[Order] ASC
        `;

        try {
            const result = await this.dbContext.query(query, { todoId });
            return result.recordset || [];
        } catch (error) {
            console.error('Error getting subtasks by todo id:', error);
            throw error;
        }
    }

    /**
     * Get a specific subtask by ID
     * @param {number} id - Subtask ID
     * @returns {Promise<Object|null>} Subtask item or null if not found
     */
    async getById(id) {
        const query = `
            SELECT
                s.Id,
                s.TodoId,
                s.Text,
                s.Complete,
                s.[Order],
                s.CreatedAt,
                s.UpdatedAt
            FROM Subtasks s
            WHERE s.Id = @id
        `;

        try {
            const result = await this.dbContext.query(query, { id });
            return result.recordset[0] || null;
        } catch (error) {
            console.error('Error getting subtask by id:', error);
            throw error;
        }
    }

    /**
     * Create a new subtask
     * @param {Object} subtaskData - Subtask data
     * @param {number} subtaskData.todoId - Parent Todo ID
     * @param {string} subtaskData.text - Subtask text
     * @param {boolean} [subtaskData.complete=false] - Completion status
     * @param {number} subtaskData.order - Order position
     * @returns {Promise<Object>} Created Subtask item
     */
    async create(subtaskData) {
        const { todoId, text, complete = false, order } = subtaskData;
        const now = this.dbContext.getCurrentTimestamp();

        if (order === undefined || order === null) {
            throw new Error('Order is required when creating a subtask');
        }

        const query = `
            INSERT INTO Subtasks (TodoId, Text, Complete, [Order], CreatedAt, UpdatedAt)
            OUTPUT INSERTED.*
            VALUES (@todoId, @text, @complete, @order, @createdAt, @updatedAt)
        `;

        const parameters = {
            todoId,
            text,
            complete,
            order,
            createdAt: now,
            updatedAt: now
        };

        try {
            const result = await this.dbContext.query(query, parameters);
            return result.recordset[0];
        } catch (error) {
            console.error('Error creating subtask:', error);
            throw error;
        }
    }

    /**
     * Update an existing subtask
     * @param {number} id - Subtask ID
     * @param {Object} updateData - Data to update
     * @param {string} [updateData.text] - Subtask text
     * @param {boolean} [updateData.complete] - Completion status
     * @param {number} [updateData.order] - Order position
     * @returns {Promise<Object|null>} Updated Subtask item or null if not found
     */
    async update(id, updateData) {
        const { text, complete, order } = updateData;
        const updatedAt = this.dbContext.getCurrentTimestamp();

        // Build dynamic query based on provided fields
        const updateFields = [];
        const parameters = { id, updatedAt };

        if (text !== undefined) {
            updateFields.push('Text = @text');
            parameters.text = text;
        }
        if (complete !== undefined) {
            updateFields.push('Complete = @complete');
            parameters.complete = complete;
        }
        if (order !== undefined) {
            updateFields.push('[Order] = @order');
            parameters.order = order;
        }

        if (updateFields.length === 0) {
            // No fields to update, just return the existing record
            return await this.getById(id);
        }

        updateFields.push('UpdatedAt = @updatedAt');

        const query = `
            UPDATE Subtasks
            SET ${updateFields.join(', ')}
            OUTPUT INSERTED.*
            WHERE Id = @id
        `;

        try {
            const result = await this.dbContext.query(query, parameters);
            return result.recordset[0] || null;
        } catch (error) {
            console.error('Error updating subtask:', error);
            throw error;
        }
    }

    /**
     * Delete a subtask
     * @param {number} id - Subtask ID
     * @returns {Promise<boolean>} True if deleted, false if not found
     */
    async delete(id) {
        const query = `
            DELETE FROM Subtasks
            WHERE Id = @id
        `;

        try {
            const result = await this.dbContext.query(query, { id });
            return result.rowsAffected[0] > 0;
        } catch (error) {
            console.error('Error deleting subtask:', error);
            throw error;
        }
    }

    /**
     * Delete all subtasks for a specific Todo item
     * @param {number} todoId - Todo ID
     * @returns {Promise<number>} Number of deleted subtasks
     */
    async deleteByTodoId(todoId) {
        const query = `
            DELETE FROM Subtasks
            WHERE TodoId = @todoId
        `;

        try {
            const result = await this.dbContext.query(query, { todoId });
            return result.rowsAffected[0] || 0;
        } catch (error) {
            console.error('Error deleting subtasks by todo id:', error);
            throw error;
        }
    }

    /**
     * Bulk update subtasks for a Todo item (used for reordering and batch updates)
     * @param {number} todoId - Todo ID
     * @param {Array} subtasks - Array of subtask data with id, text, complete, order
     * @returns {Promise<Array>} Array of updated subtasks
     */
    async bulkUpdate(todoId, subtasks) {
        const transaction = await this.dbContext.beginTransaction();

        try {
            const results = [];

            for (const subtaskData of subtasks) {
                const { id, text, complete, order } = subtaskData;

                if (id) {
                    // Update existing subtask
                    const request = transaction.request();
                    request.input('id', id);
                    request.input('text', text);
                    request.input('complete', complete);
                    request.input('order', order);
                    request.input('updatedAt', this.dbContext.getCurrentTimestamp());

                    const updateQuery = `
                        UPDATE Subtasks
                        SET Text = @text, Complete = @complete, [Order] = @order, UpdatedAt = @updatedAt
                        OUTPUT INSERTED.*
                        WHERE Id = @id AND TodoId = @todoId
                    `;

                    request.input('todoId', todoId);
                    const result = await request.query(updateQuery);
                    if (result.recordset[0]) {
                        results.push(result.recordset[0]);
                    }
                } else {
                    // Create new subtask
                    const request = transaction.request();
                    request.input('todoId', todoId);
                    request.input('text', text);
                    request.input('complete', complete);
                    request.input('order', order);
                    request.input('createdAt', this.dbContext.getCurrentTimestamp());
                    request.input('updatedAt', this.dbContext.getCurrentTimestamp());

                    const insertQuery = `
                        INSERT INTO Subtasks (TodoId, Text, Complete, [Order], CreatedAt, UpdatedAt)
                        OUTPUT INSERTED.*
                        VALUES (@todoId, @text, @complete, @order, @createdAt, @updatedAt)
                    `;

                    const result = await request.query(insertQuery);
                    if (result.recordset[0]) {
                        results.push(result.recordset[0]);
                    }
                }
            }

            await transaction.commit();
            return results;
        } catch (error) {
            await transaction.rollback();
            console.error('Error in bulk update subtasks:', error);
            throw error;
        }
    }

    /**
     * Reorder subtasks for a Todo item
     * @param {number} todoId - Todo ID
     * @param {Array<{id: number, order: number}>} orderUpdates - Array of subtask ID and new order
     * @returns {Promise<Array>} Array of updated subtasks
     */
    async reorder(todoId, orderUpdates) {
        const transaction = await this.dbContext.beginTransaction();

        try {
            const results = [];

            for (const { id, order } of orderUpdates) {
                const request = transaction.request();
                request.input('id', id);
                request.input('todoId', todoId);
                request.input('order', order);
                request.input('updatedAt', this.dbContext.getCurrentTimestamp());

                const updateQuery = `
                    UPDATE Subtasks
                    SET [Order] = @order, UpdatedAt = @updatedAt
                    OUTPUT INSERTED.*
                    WHERE Id = @id AND TodoId = @todoId
                `;

                const result = await request.query(updateQuery);
                if (result.recordset[0]) {
                    results.push(result.recordset[0]);
                }
            }

            await transaction.commit();
            return results;
        } catch (error) {
            await transaction.rollback();
            console.error('Error reordering subtasks:', error);
            throw error;
        }
    }

    /**
     * Get the next order value for a new subtask
     * @param {number} todoId - Todo ID
     * @returns {Promise<number>} Next order value
     */
    async getNextOrder(todoId) {
        const query = `
            SELECT COALESCE(MAX([Order]), 0) + 1 AS nextOrder
            FROM Subtasks
            WHERE TodoId = @todoId
        `;

        try {
            const result = await this.dbContext.query(query, { todoId });
            return result.recordset[0].nextOrder;
        } catch (error) {
            console.error('Error getting next order:', error);
            throw error;
        }
    }

    /**
     * Check if a subtask exists
     * @param {number} id - Subtask ID
     * @returns {Promise<boolean>} True if exists, false otherwise
     */
    async exists(id) {
        const query = `
            SELECT COUNT(*) as count
            FROM Subtasks
            WHERE Id = @id
        `;

        try {
            const result = await this.dbContext.query(query, { id });
            return result.recordset[0].count > 0;
        } catch (error) {
            console.error('Error checking if subtask exists:', error);
            throw error;
        }
    }

    /**
     * Get completed subtasks count for a Todo item
     * @param {number} todoId - Todo ID
     * @returns {Promise<{total: number, completed: number}>} Subtask completion stats
     */
    async getCompletionStats(todoId) {
        const query = `
            SELECT
                COUNT(*) as total,
                SUM(CASE WHEN Complete = 1 THEN 1 ELSE 0 END) as completed
            FROM Subtasks
            WHERE TodoId = @todoId
        `;

        try {
            const result = await this.dbContext.query(query, { todoId });
            const { total, completed } = result.recordset[0];
            return { total, completed: completed || 0 };
        } catch (error) {
            console.error('Error getting completion stats:', error);
            throw error;
        }
    }
}

module.exports = SubtaskRepository;