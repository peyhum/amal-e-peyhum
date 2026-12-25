# Agent instructions

This is an open source project, so everything here may be read by anyone.

The owner decided on 2026-12-25 that it is an online app only: no desktop version. It is hosted on Azure with the Bicep files in `infra`. It started from code in a private app and is now separate from it. Do not copy code, history or data across without the owner asking.

- Never add secrets, client data, company logos or code that belongs to one app.
- Write each component from plain HTML and the WAI-ARIA patterns. Never copy code, styles or icons from another vendor's components.
- Use Feather icons only.
- Ask before adding a package.
- Every component works by keyboard, has an accessible name, and takes its colours and sizes from the `--amal-` variables.
- Components never save data. They report what happened through an `EventCallback`.
- Show each component in `samples/Demo`, with made-up data.
- Never deploy, or connect to an Azure subscription, without the owner asking for that exact step. `bicep build` and `bicep lint` work without one.
- Put no passwords or keys in Bicep. Use managed identity and Entra.
