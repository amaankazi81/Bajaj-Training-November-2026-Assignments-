export default class Comments{
    constructor(public postId:number, public id:number, public name:string, public email:string, public body:string) {
    }

    getCommentInfo():string{
        return `Post id is ${this.postId} of User with Id id ${this.id} has Name ${this.name}, Email : ${this.email} and Body ${this.body} `
    }
}

const comment = new Comments(101, 1, "Salary Events Discussion", "amaankazi10225@gmail.com", "First Salary Discussion with Manager!")
console.log(comment.getCommentInfo())