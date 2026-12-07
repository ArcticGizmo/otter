---
name: bump-version
description: Bump the Otter version and refresh the changelog. Determines the next version from the LAST GIT TAG (not the csproj value, which can drift), bumps src/Otter.csproj, backfills changelog sections for any tagged versions that were never documented, summarises every change since the last tag into a new CHANGELOG.md section, folds in the Unreleased section, clears Unreleased, and prints the new version plus its changelog entries. Use when the user says "bump version", "bump the version", "/bump-version", or wants to cut a new release entry.
---

# Bump Version

Bumps Otter to the next version and brings `CHANGELOG.md` up to date.

## Why the tag, not the csproj

The version in `src/Otter.csproj` and the `[Unreleased]` changelog section both drift —
sometimes a version gets tagged without the csproj or changelog catching up. The **last git
tag is the source of truth**. Always derive the next version from it.

## Steps

### 1. Gather everything in one batch

Run this single block first — it collects the tag, the new commits, and the dates for any
backfill, so you don't make repeated round-trips:

```bash
LAST_TAG=$(git tag --sort=-v:refname | head -1)
echo "LAST_TAG=$LAST_TAG"
echo "=== all tags (oldest→newest) ==="; git tag --sort=v:refname
echo "=== new commits on HEAD since $LAST_TAG ==="
git log $LAST_TAG..HEAD --no-merges --date=short --pretty=format:'%h %ad %s'
```

Parse `LAST_TAG` as `vMAJOR.MINOR.PATCH`. The next version is the same with **PATCH + 1**
(e.g. `v0.2.0` → `v0.2.1`). Call it `$NEXT` (csproj wants it without the `v`, e.g. `0.2.1`).
If there are no tags at all, fall back to the csproj `<Version>` and bump that, and say so.

**Scope is `HEAD`, deliberately.** Only commits reachable from `HEAD` are releasing. Do **not**
use `--all` — it drags in unmerged worktree/branch WIP that isn't shipping, which is both
wrong and slow. If you know specific work landed on another branch that *is* part of this
release, add that branch explicitly; otherwise stay on `HEAD`.

Most commit subjects are self-explanatory — summarise straight from them. Only `git show
<hash>` a commit when its subject is genuinely opaque (e.g. "tweaks", "first pass"). Skip
noise entirely: stash entries (`WIP on…`, `index on…`), pure-WIP commits, and plumbing a user
would never notice (version bumps, release-pipeline tweaks, internal refactors). Collapse
related commits into the single *net* change they add up to (see "What to write" in step 4).

### 2. Bump the csproj

Edit the `<Version>` element in `src/Otter.csproj` to `$NEXT` (no `v` prefix). Leave
everything else untouched — set it to `$NEXT` regardless of its current value.

### 3. Backfill any missing tagged versions

A version can be tagged without ever getting a changelog section. From the tag list in step 1,
find tags with **no** matching `## [v…]` heading in `CHANGELOG.md`. For each missing tag
(oldest first), get its commits and date in one call, scoped to that tag's range:

```bash
# fill in <prev_tag> and <tag>; --date=short on the last line gives the heading date
git log <prev_tag>..<tag> --no-merges --date=short --pretty=format:'%h %ad %s'; \
  git log -1 --format='HEADING_DATE=%cd' --date=short <tag>
```

Insert each backfilled `## [v<tag>] - YYYY-MM-DD` (using its own tag date, not today) in the
correct reverse-chronological slot, applying the same summarising rules below. Do every
missing tag, not just the latest.

### 4. Rewrite the changelog

In `CHANGELOG.md`:

- **Create a new section** directly under `## [Unreleased]`, titled
  `## [v$NEXT] - YYYY-MM-DD` using today's date.
- Fill it with the summarised, user-facing bullets from step 1. **Fold in** anything already
  sitting in the `[Unreleased]` section — those changes are part of this release.
- **Clear the `[Unreleased]` section** so it sits empty (keep the `## [Unreleased]` heading
  and the `---` separators; just remove its bullets).
- Preserve the existing file format exactly: heading style, the `---` separators, and the
  reverse-chronological order (newest version on top).

#### What to write

- **Write for the end user, not the developer.** Describe what changed for someone *using*
  Otter. Mention implementation details only when they genuinely matter to the user (e.g.
  "existing settings carry over"). Internal refactors, file moves, and plumbing don't get a
  bullet at all.
- **Keep bullets snappy.** A few words to a short sentence, not a paragraph. Cut "now", "the
  ability to", "you can now". Prefer "Snooze from the tray" over "You can now snooze Otter from
  the tray".
- **Lead with a bold label where it helps.** The existing entries open feature bullets with a
  short bold lead-in (e.g. `**Live status preview** — …`); match that for notable features and
  use plain bullets for smaller changes.
- **Describe the cumulative change, not the commit trail.** A version's section is the net
  difference from the previous version — the end state, not the journey. If a feature was
  added, then fixed, then tweaked across several commits, that's *one* bullet describing the
  finished feature. Never list intra-version fixes to something that didn't exist in the last
  release; the user never saw the broken version.

#### Tone

Otter's changelog has a clean, plain voice — clear bullets that say what changed and why it
matters to the user, no marketing fluff and no forced jokes. Match the register of the
existing entries. Don't invent changes that didn't happen.

### 5. Report back

Print, plainly:

- The next version number (e.g. `v0.2.1`).
- The exact changelog entries you wrote for that version.
- If you backfilled any missing tagged versions, list which ones and show their entries too.

## Notes

- This skill does **not** commit, tag, or push — it only edits the two files and reports.
  Tagging happens separately: `/release-next-version` merges the branch, tags it with the csproj version and watches the Release workflow.
- Only the patch component is bumped by default. If the user wants a minor/major bump, they'll
  say so — follow their instruction instead of auto-incrementing patch.
- The changelog is embedded into the app (`Otter.CHANGELOG.md`) and rendered on the settings
  window's Changelog page, so keep it to the markdown subset that page understands: `##`/`###`
  headings, `-` bullets, `>` blockquotes, `---` rules, and inline `**bold**`/`*italic*`/links.
