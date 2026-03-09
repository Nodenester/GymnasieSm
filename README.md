# GymnasieSm

> **November 2022** -- Swedish high school (Gymnasie) project

---

A small C# console application exploring combinatorial pair-finding in lists of numbers. Given a list of floats, the program finds all triples `(x, y, x-y)` where each element exists in the original list.

## Tech Stack

- **Language:** C# 10
- **Framework:** .NET 6.0
- **IDE:** Visual Studio 2022

## Project Structure

```
GymnasieSm/
  Data/Pair.cs          -- Data model for number pairs/triples
  Math/FindAllPairs.cs  -- Core algorithm: enumerate valid triples
  Math/CleanPairs.cs    -- (Stub) pair deduplication
  Program.cs            -- Entry point
```

## License

MIT

## Status

**Archived** -- This repository is kept for historical reference and is not actively maintained.
