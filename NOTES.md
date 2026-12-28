# MYT-3108 notes

## What the agent proposed

The agent parameterized search text but removed apostrophes, breaking provider-name searches. It also sanitized sort text instead of restricting it to known columns, leaving SQL structure under user control. Exact matching replaced the product's case-insensitive contains search and hid valid partial results.

## What I changed and why

Sort columns now map only the supported date, amount, and status options to fixed SQL identifiers; unsupported options throw ArgumentException. Search text stays parameterized and retains apostrophes. Its substring pattern escapes backslash, percent, and underscore so the search remains partial without allowing LIKE metacharacters to enumerate results. The incorrect exact-match test now asserts the intended partial-search behavior.

## Evidence

Regression tests cover case-insensitive partial matches, apostrophe-containing provider names, literal percent searches, invalid sort rejection, and the existing SQL-injection probe. The repository acceptance checker also verifies member isolation, valid sort ordering, and the required search results. Run `dotnet test tests/Claims.Tests` and `dotnet run --project check` to verify the changes.
