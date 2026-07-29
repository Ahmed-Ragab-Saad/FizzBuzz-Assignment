# FizzBuzz Detector

A .NET implementation of the FizzBuzz coding challenge.

## Overview

This application processes an input string and replaces:

- Every **3rd** alphanumeric word with **Fizz**
- Every **5th** alphanumeric word with **Buzz**
- Every **15th** alphanumeric word with **FizzBuzz**

The application also returns the total number of replacements performed.

Only **alphanumeric words** are considered when calculating word positions. Whitespace and punctuation are preserved in the output.

---

## Project Structure

```
FizzBuzz.sln
│
├── FizzBuzz.App     // Console application
├── FizzBuzz.Core        // Core business logic
└── FizzBuzz.Tests       // xUnit unit tests
```

---

## Technologies

- C#
- .NET
- xUnit

---

## Design

The solution follows a simple layered structure:

- **FizzBuzz.Core**
  - Contains the application logic.
  - `FizzBuzzDetector`
  - `FizzBuzzResult`

- **FizzBuzz.App**
  - Console application that demonstrates how to use the detector.

- **FizzBuzz.Tests**
  - Contains xUnit unit tests covering the main scenarios.

---

## Features

- Replaces every 3rd, 5th and 15th alphanumeric word.
- Preserves punctuation before and after words.
- Preserves spaces, tabs and new lines.
- Ignores tokens that contain no alphanumeric characters.
- Returns both the transformed string and the replacement count.
- Includes unit tests for the main use cases.

---

## Running the Application

Build the solution:

```bash
dotnet build
```

Run the console application:

```bash
dotnet run --project FizzBuzz.App
```

---

## Running Unit Tests

Execute all tests:

```bash
dotnet test
```

---

## Example

### Input

```
Mary had a little lamb
Little lamb, little lamb
Mary had a little lamb
It's fleece was white as snow
```

### Output

```
Mary had Fizz little Buzz
Fizz lamb, little Fizz
Buzz had Fizz little lamb
FizzBuzz fleece was Fizz as Buzz
```

Count:

```
9
```

---

## Notes

- The implementation does not rely on built-in FizzBuzz utilities or third-party libraries.
- The detection logic processes only alphanumeric words.
- Code is documented and covered by unit tests.