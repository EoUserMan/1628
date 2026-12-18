# 16 → 28

A small local-only Among Us IL2CPP mod.

- When you send the exact chat message `16`, it attempts to add `28` to your local chat in red.
- The response is added through the local chat UI; it is not sent as a separate network chat message.
- Built for the Android/IL2CPP reference set supplied for this repository.

## Build

Place the contents of `OnePlayer-refs.zip` in the repository so the folders `refs/runtime` and `refs/interop` exist, then run **Actions → Build 16 → 28 mod**. The compiled DLL is published as a workflow artifact.

> Compatibility note: Among Us updates can change internal chat method names/signatures. Verify the mod in the target game version before relying on it.