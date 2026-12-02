---
name: staged-spec-workflow
description: Set up and run a software project in stages with coding agents, using a __specs__ folder with plan.md, deuda_tecnica.md, one folder of specs per stage, one prompt per stage, one commit per sub-spec, one git branch per stage, and a handoff prompt for the next agent at the end of every stage. Use this skill whenever the user starts a new project to be built with agents, asks for a plan.md or deuda_tecnica.md, asks to write the specs or sub-specs of a stage, asks to execute or continue a spec or stage, or mentions etapa, stage, sub-spec, handoff, or "prompt for the next agent". Also use it when the user wants to split a big project into agent-sized pieces, even if they do not name the methodology.
---

# Staged Spec Workflow

A project is built like a building, floor by floor. The plan is the blueprint. Each stage is one floor. Each sub-spec is one task inside that floor, and each task leaves exactly one commit behind. The deuda tecnica file is the punch list: things that were let pass or are wrong and must be fixed later. One agent builds one floor, then leaves written instructions for the agent that builds the next one.

## Folder layout

Everything lives in a `__specs__` folder at the repo root.

- `plan.md`: the whole project split into stages.
- `deuda_tecnica.md`: the owner's list of deferred or known-wrong things.
- One folder per stage, numbered in hundreds and named in snake_case: `100_architecture_and_configuration`, `200_data_masker_engine`, and so on.
- Inside each stage folder: a `spec.md` (the overview of the stage) and one file per sub-spec, numbered after the stage: `101_centralized_configuration_module.md`, `102_security_roles_definition.md`, and so on.

Templates for every file are in `references/templates.md`. Read it before creating any of these files.

## Language and style of every .md file

- No emojis.
- No diagrams of any kind: no Mermaid, no ASCII art, no box drawings. Folder trees and flows are described with plain lists or sentences.
- Simple language. Short sentences. Say what is going on and why, as if explaining to a teammate who has not seen the project.
- Analogies are welcome when they make something easier to understand.
- Write the documents in the language the user uses for the project. If it is not clear, ask once.

## Which mode applies

Look at what the user asked and pick one.

1. Planning: the project has no `__specs__/plan.md` yet, or the user wants to define or change stages.
2. Writing specs: the plan exists and the user wants the spec.md and sub-specs for one stage.
3. Executing: the user (or a prompt) asks to carry out a stage spec.

If the user asks for more than one mode at once, do them in order, but never write specs for several stages in one go unless asked. One stage per prompt is the whole point.

## Mode 1: Planning

1. Get the minimum context: what the project is, the stack, what exists already, and any hard constraints. If the user already gave this, do not ask again. Ask at most a few questions, all at once.
2. Split the work into stages. A stage should be something one agent can finish in one session, produce a working or verifiable result, and be reviewed by the user as a unit. Order the stages so each one only depends on earlier ones. Foundations come first (configuration, roles, base structure), then the core pieces, then the interface, then integration and migration.
3. Create `__specs__/plan.md` using the template. Every stage gets: a goal, what done looks like, what it depends on, its branch name, and a status.
4. Create `__specs__/deuda_tecnica.md` using the template, empty apart from its header and format.
5. Do not write stage specs yet. Tell the user the plan is ready and that the next step is to ask for the specs of the first stage.

## Mode 2: Writing specs for a stage

1. Read `plan.md`, `deuda_tecnica.md`, and the specs of earlier stages if they exist, so the new stage fits what is already decided.
2. Create the stage folder and its `spec.md`: goal, scope, what is out of scope, the list of sub-specs in order, and the checks that say the stage is finished.
3. Create one file per sub-spec. A sub-spec is small enough to be one commit: one coherent change that can be verified on its own. If a sub-spec needs two unrelated commits, split it.
4. Always make the last sub-spec of the stage a closing one: it runs the final checks of the stage (build, tests, cleanup) and ends with the handoff prompt for the next agent. If the stage is the last one in the plan, the closing sub-spec ends with a short final summary instead.
5. Number the sub-specs after the stage: stage 300 has 301, 302, 303.
6. Update the stage entry in `plan.md` if the real scope changed while writing.

## Mode 3: Executing a stage

Start of the stage:

1. Read `plan.md`, `deuda_tecnica.md`, the stage `spec.md`, and then every sub-spec of the stage in order, before changing anything.
2. Check the repo state: current branch and a clean working tree. If the tree is not clean, stop and tell the user.
3. Create the stage branch from the base the prompt names. If the prompt names none, branch from the previous stage branch if it exists and is not merged yet, otherwise from main. Use the branch name from `plan.md`.
4. Set the stage status in `plan.md` to in progress. This change goes in the first sub-spec commit.

For each sub-spec, in order:

1. Do exactly what the sub-spec says. Nothing extra.
2. Run the checks the sub-spec asks for. Do not commit work that fails them.
3. Make one commit for the sub-spec, following the git rules below.
4. If you notice something wrong or unfinished that is outside the sub-spec, do not fix it. Add an entry to `deuda_tecnica.md` and include that edit in the same commit.
5. If the sub-spec cannot be done as written, stop. Explain what blocks it and what you would change. Do not skip it and do not silently rewrite it.

End of the stage, inside the last sub-spec:

1. Make its commit like any other.
2. Check every item in the "done when" list of the stage `spec.md` and report which are met.
3. Set the stage status in `plan.md` to done (include it in the last commit).
4. Do not merge into main. The user decides when and how to merge.
5. Write the handoff prompt for the next agent as the final part of your reply, using the template. It is not committed unless the user asks.

## Git rules

- One branch per stage, plus main. Branch names describe the topic in lowercase with hyphens, for example `architecture-and-configuration`. They are listed in `plan.md`.
- One commit per sub-spec. Not more, not fewer.
- The commit message never mentions the spec name, the spec number, the word spec, stage, sub-spec, agent, or the methodology. It describes the change itself in plain words, as any normal commit would: "Add centralized configuration module", "Define security roles". If the repo already has a commit style, follow it.
- Never rewrite history on a branch that has been shared, and never force push.
- Never commit to main directly.

## deuda_tecnica.md rules

- The file belongs to the user. Never delete or reword existing entries.
- An agent may append an entry only for something found outside the current sub-spec. Each entry says where it is, what is wrong or missing, why it was left, and when it should be handled.
- If an agent has to leave part of a sub-spec undone with the user's agreement, it is logged here too.
- When reading the file at the start of a stage, treat open entries as context. Do not fix them unless the sub-spec asks for it.

## Handoff prompt

The prompt must work for an agent that knows nothing about the previous session. It is written as plain text the user can paste directly, using the template in `references/templates.md`. It must contain:

- A short description of the project and where it stands.
- The stage to execute next, with the path to its spec.md.
- The branch to create and which branch to create it from.
- The files to read first: `plan.md`, `deuda_tecnica.md`, the next stage spec.md and sub-specs, and the specs of the stage just finished if they matter.
- What the previous stage decided or changed that the next one must respect, including anything that differs from what the specs said.
- The working rules: one commit per sub-spec, commit message rules, deuda_tecnica rules, no merge to main, and the requirement to end with a handoff prompt of its own.
- If specs for the next stage do not exist yet, say so and make the first task writing them (Mode 2) for the user to review before any code is written.

## What not to do

- Do not execute more than one stage in a single prompt.
- Do not create commits that bundle several sub-specs.
- Do not put spec names or numbers in commit messages.
- Do not use emojis or diagrams in any generated document.
- Do not touch main.
- Do not invent stages or sub-specs that are not in the plan without telling the user.
