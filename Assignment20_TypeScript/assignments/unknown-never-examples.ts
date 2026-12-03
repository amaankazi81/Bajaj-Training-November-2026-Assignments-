//unknown type - Use unknown when you do not know the shape of incoming data at compile time and want the compiler to make you validate it first.
function parseUserAge(raw: unknown): number {
  if (typeof raw === "number" && !Number.isNaN(raw)) {
    return raw;
  }
  if (typeof raw === "string") {
    const parsed = Number(raw);
    if (!Number.isNaN(parsed)) return parsed;
  }
  throw new Error("Invalid age value");
}

console.log(parseUserAge(25))

//never type - Use never when a code path should be impossible or never return normally.
function fail(message: string): never {
  throw new Error(message);
}

function runForever(): never {
  while (true) {
    fail("Never Example!!")
  }
}

console.log(runForever())