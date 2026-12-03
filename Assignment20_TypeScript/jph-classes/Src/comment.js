export default class Comments {
    postId;
    id;
    name;
    email;
    body;
    constructor(postId, id, name, email, body) {
        this.postId = postId;
        this.id = id;
        this.name = name;
        this.email = email;
        this.body = body;
    }
    getCommentInfo() {
        return `Post id is ${this.postId} of User with Id id ${this.id} has Name ${this.name}, Email : ${this.email} and Body ${this.body} `;
    }
}
const comment = new Comments(101, 1, "Salary Events Discussion", "amaankazi10225@gmail.com", "First Salary Discussion with Manager!");
console.log(comment.getCommentInfo());
//# sourceMappingURL=comment.js.map