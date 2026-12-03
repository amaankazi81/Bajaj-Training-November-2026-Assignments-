import { User } from "./user.js";
import { Post } from "./post.js";
import Comments from "./comment.js"; 
import { Todo } from "./todos.js";


export async function fetchJson<T>(name:string): Promise<T> {
    const url:string = `https://jsonplaceholder.typicode.com/${name}` 
  const response = await fetch(url);

  if (!response.ok) {
    throw new Error(`HTTP ${response.status}: ${response.statusText}`);
  }

  return (await response.json()) as T;
}

// const Users = await fetchJson<User>("users")
// console.log(Users)

// const Posts = await fetchJson<Post>("posts")
// console.log(Posts)