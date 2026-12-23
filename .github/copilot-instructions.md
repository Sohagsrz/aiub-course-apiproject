# Copilot Instructions

## Project Guidelines
- User prefers beginner-friendly synchronous C# code: avoid Task and async/await, avoid AsNoTracking and ToListAsync, use simple method names and straightforward return types, and avoid complex LINQ.
- Use explicit multi-line if statements instead of ternary return expressions, for example checking null and returning NotFound(), then returning Ok(value).
- Use simple concrete collection return types such as List<T> instead of IReadOnlyList<T>.