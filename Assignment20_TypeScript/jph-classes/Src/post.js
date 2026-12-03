export class Post {
    userId;
    id;
    title;
    body;
    constructor(userId, id, title, body) {
        this.userId = userId;
        this.id = id;
        this.title = title;
        this.body = body;
    }
    getPostInfo() {
        return `User id is ${this.userId} and Id ${this.id} has post Title ${this.title} with body ${this.body} `;
    }
}
const post = new Post(1, 101, "First Post", "First Post on TypeScript");
console.log(post.getPostInfo());
//# sourceMappingURL=post.js.map