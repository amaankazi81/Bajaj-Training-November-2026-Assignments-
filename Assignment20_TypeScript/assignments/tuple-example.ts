// A tuple in TypeScript is a typed array with a fixed length and a specific type at each index ([Type0, Type1, ...]). Unlike a regular array (string[]), where every element shares the same type and the length is arbitrary, a tuple enforces both the order and exact type of each position.


// Index 0 must be a string, index 1 must be a number
let userScore: [string, number] = ["Aarav", 95];

userScore[0].toUpperCase(); // OK — TypeScript knows index 0 is a string
userScore[1].toFixed(2);    // OK — TypeScript knows index 1 is a number

// Error: Type 'number' is not assignable to type 'string'
// userScore = [95, "Aarav"];

// Optional third element (?)
type RgbaColor = [r: number, g: number, b: number, alpha?: number];
const red: RgbaColor = [255, 0, 0];
const semiRed: RgbaColor = [255, 0, 0, 0.5];

// Rest elements (...) for variable-length trailing items
type Command = [action: string, ...args: string[]];
const gitCommit: Command = ["commit", "-m", "Initial commit"];

function divide(dividend: number, divisor: number): [quotient: number, remainder: number] {
  return [Math.floor(dividend / divisor), dividend % divisor];
}

const [quotient, remainder] = divide(17, 5); // quotient = 3, remainder = 2