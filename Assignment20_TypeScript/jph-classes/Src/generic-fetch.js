export async function fetchJson(name) {
    const url = `https://jsonplaceholder.typicode.com/${name}`;
    const response = await fetch(url);
    if (!response.ok) {
        throw new Error(`HTTP ${response.status}: ${response.statusText}`);
    }
    return (await response.json());
}
// const Users = await fetchJson<User>("users")
// console.log(Users)
// const Posts = await fetchJson<Post>("posts")
// console.log(Posts)
//# sourceMappingURL=generic-fetch.js.map