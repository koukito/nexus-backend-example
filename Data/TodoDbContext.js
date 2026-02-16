const sql = require('mssql');

/**
 * TodoDbContext - Database context for Todo application
 * Provides database connection and configuration for SQL Server
 * Similar to Entity Framework Core's DbContext
 */
class TodoDbContext {
    constructor() {
        this.config = {
            server: process.env.DB_SERVER || 'localhost',
            database: process.env.DB_DATABASE || 'TodoDatabase',
            user: process.env.DB_USER,
            password: process.env.DB_PASSWORD,
            options: {
                encrypt: true,
                trustServerCertificate: process.env.NODE_ENV === 'development'
            },
            pool: {
                max: 10,
                min: 0,
                idleTimeoutMillis: 30000
            }
        };

        this.pool = null;
    }

    /**
     * Initialize database connection pool
     */
    async initialize() {
        try {
            this.pool = await sql.connect(this.config);
            console.log('Database connection established successfully');
            return this.pool;
        } catch (error) {
            console.error('Database connection failed:', error);
            throw error;
        }
    }

    /**
     * Get database connection pool
     * @returns {ConnectionPool} SQL Server connection pool
     */
    getPool() {
        if (!this.pool) {
            throw new Error('Database not initialized. Call initialize() first.');
        }
        return this.pool;
    }

    /**
     * Execute a query with parameters
     * @param {string} query - SQL query
     * @param {Object} parameters - Query parameters
     * @returns {Promise<Object>} Query result
     */
    async query(query, parameters = {}) {
        const pool = this.getPool();
        const request = pool.request();

        // Add parameters to the request
        Object.keys(parameters).forEach(key => {
            request.input(key, parameters[key]);
        });

        return await request.query(query);
    }

    /**
     * Begin a database transaction
     * @returns {Promise<Transaction>} Database transaction
     */
    async beginTransaction() {
        const pool = this.getPool();
        const transaction = new sql.Transaction(pool);
        await transaction.begin();
        return transaction;
    }

    /**
     * Close database connection
     */
    async close() {
        if (this.pool) {
            await this.pool.close();
            this.pool = null;
            console.log('Database connection closed');
        }
    }

    /**
     * Create database tables if they don't exist
     */
    async createTablesIfNotExists() {
        const createTodosTable = `
            IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Todos' AND xtype='U')
            CREATE TABLE Todos (
                Id INT IDENTITY(1,1) PRIMARY KEY,
                Text VARCHAR(500) NOT NULL,
                DueDate DATETIME2 NULL,
                Priority VARCHAR(10) NOT NULL DEFAULT 'Medium',
                CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
                UpdatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE()
            )
        `;

        const createSubtasksTable = `
            IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Subtasks' AND xtype='U')
            CREATE TABLE Subtasks (
                Id INT IDENTITY(1,1) PRIMARY KEY,
                TodoId INT NOT NULL,
                Text VARCHAR(500) NOT NULL,
                Complete BIT NOT NULL DEFAULT 0,
                [Order] INT NOT NULL,
                CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
                UpdatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
                FOREIGN KEY (TodoId) REFERENCES Todos(Id) ON DELETE CASCADE
            )
        `;

        try {
            await this.query(createTodosTable);
            await this.query(createSubtasksTable);
            console.log('Database tables created/verified successfully');
        } catch (error) {
            console.error('Error creating database tables:', error);
            throw error;
        }
    }

    /**
     * Get current UTC timestamp for database operations
     * @returns {Date} Current UTC date
     */
    getCurrentTimestamp() {
        return new Date();
    }
}

// Export singleton instance
const dbContext = new TodoDbContext();
module.exports = dbContext;