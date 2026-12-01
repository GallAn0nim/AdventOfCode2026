# AdventOfCode2026

My [Advent of Code 2026](https://adventofcode.com/2026) as a .NET 11 REST API — solved twice: once by me, by hand, and once by AI, so the approaches and the code can be compared (and maybe raced later).

## Endpoints

| Endpoint | Description |
| --- | --- |
| `GET /api/info/aboutAdvent` | What Advent of Code is |
| `GET /api/info/myApproach` | Why this repo has a human and an AI side |
| `GET /api/info/challenge/{dayNumber}/summary` | My result, approach and what I learnt for a day |
| `GET /api/humanAdvent/dayOne` … `dayTwentyFour` | My answers for a day with benchmarks (`404` without input, `501` until part one is solved, `partTwo: null` until part two is) |
| `GET /api/aiAdvent` | Days the AI has solved |
| `GET /api/aiAdvent/{dayNumber}` | AI answers for a day with benchmarks |

## Puzzle inputs

The Advent of Code author asks not to publish puzzle text or inputs, so this repo contains neither. The project builds without them, but the solutions and the tests need your own input.

1. Log in at [adventofcode.com/2026](https://adventofcode.com/2026) and open your input for a day, for example `https://adventofcode.com/2026/day/1/input`.
2. Save it unchanged as `input.txt` in that day's folder, with the day number as two digits:

   ```
   src/AdventOfCode2026.Api/Challenges/
   ├── Day01/
   │   ├── input.txt     your puzzle input (git-ignored)
   │   └── result.json   my summary for the day (in the repo)
   └── Day02/
       └── input.txt
   ```

3. Keep the format exactly as downloaded: plain text, one entry per line. For Day 1 that is one ID (a whole number) per line:

   ```
   312
   48
   907
   ```

The build copies the `.txt` and `.json` files in `Challenges/` next to the app and the tests, so nothing else needs configuring. A day without `input.txt` returns `404` from its endpoints.

The puzzle-input tests check the answers for my input. With your own input they fail until you replace the expected answers in `tests/AdventOfCode2026.Tests` with yours.

## Run

```bash
dotnet run --project src/AdventOfCode2026.Api
```

The API listens on `http://localhost:5221`. Requests are in `src/AdventOfCode2026.Api/AdventOfCode2026.Api.http`.

## Test

```bash
dotnet test
```
