# Repository Documentation

Keep durable engineering decisions close to the code they govern. Notion remains the planning and game-design control center; repository documentation records commands, architecture contracts, migrations, and validation that must change with implementation.

Planned M0 documents:

- `Architecture/ASSEMBLIES.md` — allowed assembly references and ownership
- `Architecture/LIFECYCLE.md` — composition root and system lifecycle
- `Validation/README.md` — local test/build commands and evidence format

Every document must name its owner role, canonical artifacts, and update trigger. Avoid copying source code or transient test logs into Markdown.
