import { Post } from "./post.js";
import Comments from "./comment.js";
import { Todo } from "./todos.js";
import { User, Address, GeoLocation } from "./user.js";
import { fetchJson } from "./generic-fetch.js";

// const users: User[] = [
//   new User(
//     1,
//     "Amaan Kazi",
//     "amaankazi81",
//     "amaan@example.com",
//     new Address(
//       "Banegar Lane",
//       "302, Poonam Apt",
//       "Mira Road",
//       401107,
//       new GeoLocation(19.28, 72.87)
//     )
//   ),
// ];

// const posts: Post[] = [
//   new Post(1, 101, "First Post", "First post on TypeScript"),
// ];

// const comments: Comments[] = [
//   new Comments(101, 201, "Amaan", "amaan@example.com", "A helpful comment"),
// ];

// const todos: Todo[] = [
//   new Todo(1, 301, "Practice TypeScript", false),
// ];

// for (const user of users) {
//   console.log(`User: ${user.name}`);
//   if (user.address) {
//     console.log(user.address.getAddressInfo());
//   }

//   const userPosts = posts.filter((post) => post.userId === user.id);
//   const userTodos = todos.filter((todo) => todo.userId === user.id);

//   for (const post of userPosts) {
//     console.log(`  Post: ${post.title}`);

//     const postComments = comments.filter(
//       (comment) => comment.postId === post.id
//     );

//     for (const comment of postComments) {
//       console.log(`    Comment: ${comment.body}`);
//     }
//   }

//   for (const todo of userTodos) {
//     console.log(`  Todo: ${todo.title} (completed: ${todo.completed})`);
//   }
// }



const users = await fetchJson<User>("users")
console.log(JSON.stringify(users, null, 2))
// const comments = await fetchJson<Comments>("comments")
// console.log(comments)
// const todos = await fetchJson("todos")
// console.log(todos)
// const posts = await fetchJson("posts")
// console.log(posts)