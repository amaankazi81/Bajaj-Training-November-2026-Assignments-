export class Todo{
    constructor(public userId:number, public id:number, public title:string, public completed:boolean) {
    }

    getTodoInfo():string{
        return `User id is ${this.userId} with Todo id ${this.id} has Todo Title ${this.title} and Todo is Completed : ${this.completed} `
    }
}

const todo = new Todo(1, 11, "Salary Event", false)
console.log(todo.getTodoInfo())

