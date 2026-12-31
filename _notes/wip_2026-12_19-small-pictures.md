# WIP: Support small pictures

Branch: `feature/19-small-pictures`
Issue: [#19](https://github.com/nogginbox/NogginSign/issues/19) (has the full packet format and colour codes)
Related docs: [Alpha protocol notes](../docs/protocol.md), [WIP for reading from a sign (#18)](wip_2026-12_18-read-from-sign.md)

## Introduction

This branch lets apps draw small pictures, such as logos and icons, and show them on a sign, alone or in a message. The protocol calls these SMALL DOTS PICTURE files. They can be up to 31 pixels high and 255 wide, which is enough for a 16 pixel high sign.

A picture works much like a string: reserve memory for it, send it, then put its insert code in a text.

## Context & Shared Knowledge

Decisions and findings that anyone picking this up needs to know.

From the issue:

- The format comes from the protocol manual (9708-8061F, sections 6.2.1 and 6.4.1, and Appendix G).
- This should show a green triangle, 3 pixels high and 5 wide:

  ```text
  _01Z00_02E$AAU0040FFFFBDU03054000_04
  _01Z00_02IB030500200_0D02020_0D22222_0D_04
  _01Z00_02AA_1B0b_14B_04
  ```

- The height and width in the picture packet must match the memory entry.
- The manual asks for a pause of at least 100 ms between the width and the first row.
- The sign goes blank while it receives a picture, so this isn't suitable for smooth animation.

From the code (2026-12-31):

- `SignFile` assumes a size in bytes. Its constructor checks the length of the data against it, and `Size` is public. Pictures have a height and width instead.
- `AllocateMemory` takes any `SignFile` and calls its `ToAllocation()`, so it should accept a picture without changes to its packet code. Its doc comments only mention texts and strings.
- `Sign.Send` writes `command.ToString()` in one go. It needs to send a picture in two parts, but still return the whole packet.
- `Packet` converts control codes to the 3-byte format, so the picture rows can end with `PacketConstants.CR`.
- `CommandCodes.WRITE_SMALL_DOTS` (`I`) already exists. There is no constant for the insert code (hex 14) yet. The one for strings is `PacketConstants.CALL_STRING`.
- `MemoryFile` already recognises pictures when reading the memory configuration. It accepts type `C` or `D`, because the manual gives both. The issue uses `D`, so check this if the sign doesn't accept the picture.
- For a picture, `MemoryFile.Size` is the height x 256 plus the width, but the CLI's `info` command would show it as bytes.
- `SetRunSequence` only takes `SignText`, so a picture has to be shown through a text.
- Code uses American spelling since #10, such as `Colors`.

From #18, about the TeleCaster (COM8, 38400 baud 8N1):

- `ReadMemoryConfiguration` works on it, so it can be used to check that a picture was allocated.
- `AllocateMemory` erases every message stored on the sign.
- Local copies of the manual (revisions E and F) are in `_local/`, which is ignored by git. The manual is copyrighted, so don't commit it.

Checked on the TeleCaster (2026-12-31), by sending raw packets and reading them back. What the user saw on the display is marked:

- It stores pictures sent in the 3-byte format, with type `D` and a 150 ms pause between the width and the first row. We didn't try it without the pause.
- The issue's 3 x 5 example and a picture 16 pixels high and 40 wide were both stored, with no serial errors.
- In a text with the default font, the 16 pixel high picture was stored in full but showed only 8 pixels high, in the middle of the sign (seen by the user). With `FULL_HEIGHT_STD` before it, it is full height. `DOUBLE_HIGH_ON` makes no difference. We don't know if it is cropped or squashed when it doesn't fit.
- It changes 8-colour (`4000`) to 3-colour (`2000`) in the memory configuration.
- It also changes the pixels to match: `4` becomes `1`, `5` becomes `2`, and `6`, `7` and `8` become `3`.
- The read command (`J` and the label) works, and replies with the same layout as the write command.
- It reports the picture as locked although we sent `U`, as it does for texts.
- A priority message hides the pictures, and `AllocateMemory` doesn't clear it. One left from the colour tag tests hid the first pictures, so clear it before looking at the sign.

Design:

- **DECIDED (2026-12-31):** Callers can write the rows as `["00200", "02020"]`. This is C# 12 syntax, so it depends on the version the calling project uses. The CLI and tests can use it. The library is set to C# 10 and doesn't need to change, but its parameter must be a type that accepts it, such as `IEnumerable<string>`.
- **DECIDED (2026-12-31):** `InsertCode` doesn't include `FULL_HEIGHT_STD`, because that would also change the font of the text after the picture. The docs explain when to add it.
- **DECIDED (2026-12-31):** `Sign.Send` has a special case for `SignPicture`, which gives the index where its rows start. `Size` moved from `SignFile` to `SizedSignFile`, a base class shared by `SignText` and `SignString`, and pictures have `Height` and `Width`. Code that reads `Size` from a `SignFile` variable stops compiling, so mention it in the release notes.

## Plan

Based on the suggested approach in the issue:

1. Send the example packets to the TeleCaster, then a picture 16 pixels high, to answer the questions below.
2. Change `SignFile` so that a file can have a height and width instead of a size in bytes.
3. Add `SignPicture`, with an `InsertCode`, a choice of the number of colours, and checks on its rows.
4. Make `Sign.Send` pause between the width and the first row.
5. Add unit tests for the packets, the insert code and the errors.
6. Update `docs/protocol.md`, including what was checked on a real sign. It and `NogginSign.Protocols/README.md` currently say pictures aren't supported.
7. Moved to a follow-up: create a `SignPicture` from a PNG in a separate project, with a CLI command such as `send-picture logo.png`.

### Acceptance criteria

- [x] Pictures can be allocated with texts and strings, sent, and shown in a text
- [x] The number of colours in the memory entry can be chosen
- [x] There is a clear error if a picture is empty, larger than 31 x 255, has rows of different lengths or uses an unknown colour
- [x] `Sign` pauses between the width and the first row
- [x] Existing texts and strings send the same packets as before
- [x] Unit tests cover the packets, the insert code and the errors
- [x] `docs/protocol.md` covers pictures, including what was checked on a real sign

### Open questions

To answer on the TeleCaster:

- [x] Do pictures work on this sign, using the 3-byte format we send? Yes.
- [x] Which of the eight colours does it show? It only stores red, green and amber. The user saw the face, which uses all three.
- [x] Can a picture and text appear side by side? Yes, seen by the user.
- [x] Can a priority message show a stored picture? Yes, seen by the user.

To decide:

- [x] Is the optional PNG conversion part of this branch, or a follow-up? A follow-up (decided 2026-12-31).

### Possible future work (out of scope for this branch)

- Creating a `SignPicture` from a PNG, in a separate project so the library doesn't need an image package
- A `<picture name="face"/>` tag in `SignMarkup`. The user is thinking about it.
- Large and RGB pictures, and animations
- Reading pictures back from a sign. The reply support it needs was added in #18.
- A picture editor in the example app

---

## Work Log

*Add entries here as tasks are completed. Format: `[date] - What was done and why`*

- 2026-12-31 — Branch created, WIP file started.
- 2026-12-31 — Sent two pictures to the TeleCaster as raw packets and read them back correctly. This replaced its text `A` and string `1` from the CLI's `string-setup`.
- 2026-12-31 — Added `SignPicture`, with the pause in `Sign`, unit tests and docs. The CLI's `info` shows a picture's height and width. Sent a 31 x 255 picture (2.2 seconds) and a 16 x 16 face to the TeleCaster with it, and both read back the same.
- 2026-12-31 — Added a picture example to the README, and one with a heart between words to `docs/protocol.md`. The user saw the heart correctly on the TeleCaster.
- 2026-12-31 — Tried the 22 built-in symbols in `Characters`. None show on the TeleCaster, and the manual only lists them for other signs, so the docs now say so.
- 2026-12-31 — Added `Emoji`, with 44 drawings 7 pixels high. All of them were stored correctly on the TeleCaster. The user looked at them all, and none need redrawing.
- 2026-12-31 — Fixed a bug from before this branch: `AllocateMemory` didn't leave room for a text's position and mode, so the sign rejected stored texts that filled their space. It now reserves 4 more bytes for each text, because special modes use one more byte than the others.
- 2026-12-31 — Added `SignPicture.WithColor`, which changes a picture's main colour, and its accents too if asked. The TeleCaster stored 12 recoloured emojis without errors.

---

## TODO / Up Next

- [ ] Open a pull request.
- [ ] Before the next NuGet release, mention pictures, emojis, the `Size` change and the fix for long texts in the release notes.
