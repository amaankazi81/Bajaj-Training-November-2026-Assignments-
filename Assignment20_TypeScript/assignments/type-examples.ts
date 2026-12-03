// type vs interface: Both are compile-time-only type contracts, but type can alias unions, primitives, and tuples while interface focuses on extendable object shapes and supports declaration merging.

// type vs class: type is erased at compile time for static type-checking only, whereas class exists at runtime with new instantiation, state, and methods (and also acts as a type).

// 1. Primitive and literal types
type UserId = string;
type HttpMethod = "GET" | "POST" | "PUT" | "DELETE";

// 2. Object type
type User = {
  id: UserId;
  name: string;
  email?: string;         // optional property
  readonly role: "admin" | "member";
};

// 3. Union & intersection types
type AdminUser = User & { permissions: string[] };
type ApiResult<T> = { ok: true; data: T } | { ok: false; error: string };

// 4. Function & tuple types
type Formatter = (input: string) => string;
type Coordinate = [latitude: number, longitude: number];

