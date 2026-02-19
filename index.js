const express = require('express');
const cors = require('cors');

const app = express();
const PORT = 3001;

app.use(cors());
app.use(express.json());

let todos = [
    { id: 1, text: 'Learn React', completed: false, priority: 1 },
    { id: 2, text: 'Build a Todo App', completed: false, priority: 2 },
    { id: 3, text: 'Deploy to Production', completed: false, priority: 3 }
];

app.get('/api/todos', (req, res) => {
    res.json(todos);
});

app.post('/api/todos', (req, res) => {
    const newTodo = {
        id: todos.length + 1,
        text: req.body.text,
        completed: false,
        priority: todos.length + 1
    };
    todos.push(newTodo);
    res.status(201).json(newTodo);
});

app.put('/todos/:id', (req, res) => {
    const { id } = req.params;
    const { text, priority } = req.body;

    // Validate request body
    if (text === undefined || priority === undefined) {
        return res.status(400).json({ error: 'Invalid request body' });
    }

    // Validate text is a non-empty string
    if (typeof text !== 'string' || text.trim() === '') {
        return res.status(400).json({ error: 'Invalid request body' });
    }

    // Validate priority is a number
    if (typeof priority !== 'number' || priority < 1) {
        return res.status(400).json({ error: 'Invalid request body' });
    }

    // Find the todo by ID
    const todo = todos.find(t => t.id === parseInt(id));

    if (!todo) {
        return res.status(404).json({ error: 'Todo item not found' });
    }

    // Update the todo
    todo.text = text;
    todo.priority = priority;

    res.json(todo);
});

// Only start the server if this file is run directly
if (require.main === module) {
    app.listen(PORT, () => {
        console.log(`Backend server running on http://localhost:${PORT}`);
    });
}

module.exports = app;
