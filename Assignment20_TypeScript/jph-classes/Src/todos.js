export class Todo {
    userId;
    id;
    title;
    completed;
    constructor(userId, id, title, completed) {
        this.userId = userId;
        this.id = id;
        this.title = title;
        this.completed = completed;
    }
    getTodoInfo() {
        return `User id is ${this.userId} with Todo id ${this.id} has Todo Title ${this.title} and Todo is Completed : ${this.completed} `;
    }
}
const todo = new Todo(1, 11, "Salary Event", false);
console.log(todo.getTodoInfo());
//# sourceMappingURL=todos.js.map