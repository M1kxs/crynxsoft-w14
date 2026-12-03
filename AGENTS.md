# Crynxsoft development rules

1. Always inspect existing project files before editing.
2. Use MonoGame and C#.
3. Preserve the existing solution and project names.
4. Use Crynxsoft as the official game title throughout the project.
5. Centralize gameplay constants in `Core/Tuning.cs`.
6. Use delta time for movement.
7. Keep individual gameplay systems in separate classes.
8. Prefer small, incremental implementations.
9. Do not add unnecessary dependencies.
10. Do not introduce unrelated features.
11. Build the project after every significant implementation.
12. Report errors and limitations honestly.
13. Explain every important implementation decision.
14. Add meaningful automated tests when introducing gameplay systems that can be tested independently.
15. Preserve existing functionality unless instructed otherwise.
16. Maintain chronological prompt documentation and Git commits. Record prompts under `docs/prompts/`; create commits only after required review and checks.
17. Never fabricate successful builds, test results, or commits.
18. Follow the Goal, Context, Constraints, Done, and Not now format for future development tasks.

Phase 01 scope is the window, player controls, custom gravity/jump/ground collision, placeholders, and documentation. No remote creation or pushing is authorized. Do not create the Phase 01 commit before user review and necessary gameplay verification.
