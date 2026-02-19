const request = require('supertest');
const app = require('./index');

describe('PUT /todos/:id endpoint', () => {
    describe('Valid requests', () => {
        test('should update a todo item with valid data', async () => {
            const response = await request(app)
                .put('/todos/1')
                .send({
                    text: 'Updated to-do item text',
                    priority: 2
                });

            expect(response.status).toBe(200);
            expect(response.body).toEqual({
                id: 1,
                text: 'Updated to-do item text',
                completed: false,
                priority: 2
            });
        });

        test('should return the updated todo item with correct id, text, and priority', async () => {
            const response = await request(app)
                .put('/todos/2')
                .send({
                    text: 'New task description',
                    priority: 1
                });

            expect(response.status).toBe(200);
            expect(response.body.id).toBe(2);
            expect(response.body.text).toBe('New task description');
            expect(response.body.priority).toBe(1);
        });
    });

    describe('Invalid ID requests', () => {
        test('should return 404 when todo ID does not exist', async () => {
            const response = await request(app)
                .put('/todos/999')
                .send({
                    text: 'Updated text',
                    priority: 1
                });

            expect(response.status).toBe(404);
            expect(response.body).toEqual({
                error: 'Todo item not found'
            });
        });
    });

    describe('Invalid request body', () => {
        test('should return 400 when text is missing', async () => {
            const response = await request(app)
                .put('/todos/1')
                .send({
                    priority: 2
                });

            expect(response.status).toBe(400);
            expect(response.body).toEqual({
                error: 'Invalid request body'
            });
        });

        test('should return 400 when priority is missing', async () => {
            const response = await request(app)
                .put('/todos/1')
                .send({
                    text: 'Updated text'
                });

            expect(response.status).toBe(400);
            expect(response.body).toEqual({
                error: 'Invalid request body'
            });
        });

        test('should return 400 when text is an empty string', async () => {
            const response = await request(app)
                .put('/todos/1')
                .send({
                    text: '',
                    priority: 1
                });

            expect(response.status).toBe(400);
            expect(response.body).toEqual({
                error: 'Invalid request body'
            });
        });

        test('should return 400 when text is only whitespace', async () => {
            const response = await request(app)
                .put('/todos/1')
                .send({
                    text: '   ',
                    priority: 1
                });

            expect(response.status).toBe(400);
            expect(response.body).toEqual({
                error: 'Invalid request body'
            });
        });

        test('should return 400 when priority is not a number', async () => {
            const response = await request(app)
                .put('/todos/1')
                .send({
                    text: 'Updated text',
                    priority: 'high'
                });

            expect(response.status).toBe(400);
            expect(response.body).toEqual({
                error: 'Invalid request body'
            });
        });

        test('should return 400 when priority is less than 1', async () => {
            const response = await request(app)
                .put('/todos/1')
                .send({
                    text: 'Updated text',
                    priority: 0
                });

            expect(response.status).toBe(400);
            expect(response.body).toEqual({
                error: 'Invalid request body'
            });
        });
    });
});
