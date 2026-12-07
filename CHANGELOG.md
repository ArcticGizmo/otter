# Changelog

All notable changes to Otter are recorded here. Otter follows [semantic versioning](https://semver.org).

## [Unreleased]

---

## [v0.3.2] - 2026-12-07

- **Edit your status in a dialog** — the Slack Status page shows your status as Slack will, with an **Edit** button. Changes only apply when you click **Save**, and Save stays off until something has actually changed.
- **All of Slack's emoji in autocomplete** — built-in emoji such as `:phone:` show up with thumbnails, alongside your workspace's custom emoji.
- **Know when custom emoji can't load** — if Otter can't fetch your workspace's emoji, a notification says why (for example, an expired connection or no network) instead of quietly showing an old or empty list.

---

## [v0.3.1] - 2026-07-30

- **Install with one command** — a single PowerShell command installs Otter, instead of downloading and running an installer by hand. It also skips the "Windows protected your PC" warning a browser download runs into.
- **Verified downloads** — every release publishes a checksum manifest, and the installer checks the download against it and refuses to install on a mismatch.
- Pin a specific version at install time instead of taking the latest.
- Otter is MIT licensed.

---

## [v0.3.0] - 2026-06-27

- **Detect any app** — Teams, Zoom, and Discord out of the box, plus your own, on a new Detection page.
- **Works with virtual audio devices** — no longer misses calls on virtual soundcards like SteelSeries Sonar.
- **Slack Status tab** — status text, emoji, and preview on their own settings page.
- **Mic-usage finder** — a live log of recent mic users to spot apps Otter isn't catching.

---

## [v0.2.1] - 2026-06-26

- **Check for updates** — from the tray menu or the About page; Otter downloads the latest release and restarts itself
- **Changelog** — a new settings page showing what changed in each release

---

## [v0.2.0] - 2026-06-26

- Slack connections now keep themselves alive — Otter refreshes the access token in the background, so a long-running session no longer drops after a few hours
- Your stored Slack token is now encrypted at rest with Windows DPAPI

---

## [v0.1.0] - 2026-06-25

The first polished release — a ground-up visual revamp on top of the original Teams-call → Slack-status core.

- **Dark design system** — a single shared theme drives every surface, with custom-painted toggles and a spinner
- **First-class settings window** — a resizable dark window with a left navigation rail and pages for Getting started, Integrations (Microsoft Teams), Snooze, and About, replacing the old cramped dialog
- **Live status preview** — see exactly how your Slack status will look as you type, with workspace emoji autocomplete
- **Polished tray** — a themed right-click menu with a colour-coded status header; left-click the tray icon to open settings
- **Snooze** — pause Otter for a while straight from the tray or settings
- **Start at login** — flip one toggle and Otter is ready every time you sign in
- **Secure Slack sign-in** — OAuth with PKCE against a hosted callback, with everything stored locally
- **App icon** — Otter now has a proper otter mark for the taskbar, window, and About page
