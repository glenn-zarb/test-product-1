# Proposal

## Why

The Mobby.Counter solution has no library for domain rules. A dedicated domain library gives future callers a common place to reference those rules without depending on an application or storage system.

## What Changes

- Include `Mobby.Counter.Domain` in the solution so contributors can discover and build it with the existing root commands.
- Limit this change to the library boundary. No counting rules have been confirmed, so the library will not introduce public placeholder types or an API for counter operations or identity.

## Capabilities

### New Capabilities

- `counter-domain`: The Mobby.Counter domain library is available to build and reference independently of an application host.

### Modified Capabilities

## Impact

The solution will list and build its first project. The getting-started instructions will need to reflect that the solution is no longer empty. No existing API changes.
