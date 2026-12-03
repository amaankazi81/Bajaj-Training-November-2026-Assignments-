//Intersection types (A & B) combine multiple types into a single type that requires a value to satisfy all of the combined types simultaneously.

type Identifiable = {
  id: string;
};

type Timestamped = {
  createdAt: Date;
  updatedAt: Date;
};

type User = {
  name: string;
  email: string;
};

// UserRecord must contain properties from all three types
type UserRecord = Identifiable & Timestamped & User;

const user: UserRecord = {
  id: "u_101",
  name: "Aarav",
  email: "aarav@example.com",
  createdAt: new Date(),
  updatedAt: new Date(),
};