export class Post{
    constructor(public userId:number, public id:number, public title:string, public body:string ) {
    }

    getPostInfo():string{
        return `User id is ${this.userId} and Id ${this.id} has post Title ${this.title} with body ${this.body} `
    }
}

const post = new Post(1, 101, "First Post", "First Post on TypeScript")
console.log(post.getPostInfo())