# WIP: Read texts, strings, settings and sign details back from a sign

Branch: `feature/18-read-from-sign`
Issue: [#18](https://github.com/nogginbox/NogginSign/issues/18) (has the full command tables)
Related docs: [Alpha protocol notes](../docs/protocol.md)

## Introduction

NogginSign can only send to a sign. The protocol also lets us ask a sign what is stored on it, how it is set up and what type of sign it is. This branch adds reading.

It would let apps show or back up what is on a sign before changing it, check that a message arrived, and lay out messages to fit the sign where it can report its size.

## Context & Shared Knowledge

Decisions and findings that anyone picking this up needs to know.

- **DECIDED (2026-12-31):** Reading is a method on `ISign`, not a new interface as the issue suggested. It is `TResult Read<TResult>(ISignRequest<TResult> request)`. It has a default implementation that throws `NotSupportedException`, so existing `ISign` implementations still compile.
- Each request is an `ISignRequest<TResult>`, which builds its packet and parses its own reply. `Reply.GetData` does the shared checks. `FakeSign.Replies` holds prepared replies.
- **DECIDED (2026-12-31):** `Sign.Read` sends requests in the 1-byte format, because the sign replies in the format of the request. `Reply` then only needs to understand the 1-byte format, and an underscore in a message can't be mistaken for a control code. `Send` still uses the 3-byte format.
- `ReadText` and `ReadString` return a `SignText` and a `SignString`, so what is read can be sent back. Limits on that:
  - The size is not the allocated size, which comes from `ReadMemoryConfiguration`.
  - `Sign.Send` writes ASCII, so characters above hex 7F are read correctly but not sent back correctly.
  - A text with a mode but no characters, such as a graphic on its own, loses the mode when sent back, because `SignText` leaves it out.
  - A position or mode we don't have a constant for throws a `NogginSignReplyException` with the raw bytes.
- `ISignRequest.ReplyTimeout` is 3 seconds by default. `ReadSignIdentity` (`F-`) waits longer for higher addresses.
- `ReadDimensions` and `ReadFirmwareVersions` return null if the sign says it doesn't support them. Any other request throws.

From the issue:

- The commands come from the protocol manual (9708-8061F, sections 6.1.2, 6.2.2, 6.3.2 and 7.13.12). See "Checked on the TeleCaster" for what was tried.
- Replies use the matching *write* command code. Asking for the day of the week (`F&`) on a Friday returns `<NUL x 20><SOH>000<STX>E&6<ETX>00A6<EOT>`.
- The checksum is the sum of every byte from `STX` to `ETX` inclusive, as four hex digits. Checked by hand against the example above (2026-12-31): it does add up to `00A6`.
- The manual's `Fv` example leaves out the `NUL`s, so the parser shouldn't depend on them.
- `F-` and `F*` reset the error status they report, so reading them has a side effect.
- `F-` is a network query, and needs a longer timeout: signs wait 1 second plus 0.5 seconds x their address.
- No command lists the modes, colours or fonts a sign supports. Most older signs can't report their dimensions, so these must be optional in the results.
- Connect only one sign when reading. The manual says to read from only one at a time.

Checked on the TeleCaster (2026-12-31, COM8, 38400 baud 8N1, type `Z`, address `00`):

- A 3-byte request gets a 3-byte reply with no `NUL`s. A 1-byte request gets a 1-byte reply with 20 `NUL`s. The checksum is over the 1-byte form in both.
- Replies start within about 10 ms.
- `F-` got no reply in either format, even after 20 seconds in the 3-byte format and 12 in the 1-byte format, or with type `?`. So `ReadSignIdentity` follows the manual, but hasn't worked on a sign.
- The sign answers requests sent to type codes `!`, `2`, `?`, `A`, `Z` and `b`, and no others. `b` is a 4160C and `2` is two-line signs. `A` isn't in the manual.
- It answers at every address from `01` to `FF`, so it ignores the address.
- New values take a while to show up in reads: up to about 1.4 seconds for the time, and 0.5 seconds for the date and day of the week. Reading sooner gives the old value.
- `FU1` and `Fv` reply with ` *** NOT SUPPORTED *** ` as the data. After the `E`, the `FU1` reply has hex 7F where `U1` should be.
- An unused text label (`Z`) gives a normal reply with no data, so it looks the same as an empty text. String `1` also came back empty, and isn't in the memory configuration.

Priority message test, sent with `Send` and read back with `Read`:

- Two sections with colours and `NO_HOLD` came back exactly the same, and gave the same packet.
- `a_5Fb` was stored as `a_b`, so `_5F` is the way to send an underscore.
- `a_b c`, with a plain underscore, left the priority message empty. This was a bug from before this branch. `Packet` now sends `_` as `_5F` (fixed 2026-12-31, checked on the sign).
- The priority message was cleared afterwards, and read back empty.

| Request | Data in the reply, after the `E` and the command's own code |
|---|---|
| `F"` | `XDF 4.31A04150003M00FFFF,0000` |
| `F#` | `FFFF,0000` |
| `F$` | `AAU4F43FFFE`, then the same for labels `B` to `K` |
| `F.` | `TUABCDEFGHIJK` |
| `F` + space | `0003` |
| `F;` | `0101XX` (the date had never been set. After `SetDate`, the year is digits.) |
| `F&` | `1` |
| `F'` | `M` |
| `F!` | `00` |
| `F*` | `@` |

From the code (2026-12-31):

- `ISign` has only `Connected`, `Connect()` and `Send()`. Apps may implement it. (Before this branch.)
- `Sign` opens the port at 38400 baud, 8N1.
- `Sign` leaves `SerialPort.Encoding` at its ASCII default, which turns bytes above hex 7F into `?`. Read replies as bytes, or their content and checksum could be wrong.
- `Packet` always writes the 3-byte format (`_01` for `SOH`), type `Z` and address `00`. Parsing is in `Reply`.
- `CommandCodes` already has `READ_TEXT` (`B`), `READ_SPECIAL` (`F`) and `READ_STRING` (`H`).
- The library targets `netstandard2.1` with C# 10. `NogginSign.Tests` can see its internals.
- Local copies of the manual (revisions E and F) may be in `_local/`, which is ignored by git. The manual is copyrighted, so don't commit it.

## Plan

Based on the suggested approach in the issue. All the steps are done. See Up Next for what is left.

1. Try `F-` and `F"` on the TeleCaster and record the raw bytes (see Open questions).
2. Add building read requests.
3. Add parsing replies, separate from serial port access so it can be tested without a sign. Cover missing `NUL`s, incomplete replies and wrong checksums.
4. Add typed results, such as `SignInfo`. Keep the raw value for sign types we don't recognise.
5. Add `Read` to `ISign` and implement it in `Sign`, with a read timeout and old input cleared before each request.
6. Let `FakeSign`, or a similar class, return prepared replies.
7. Add CLI commands, such as `info` and `read-text A`.
8. Update `docs/protocol.md`, including what was checked on a real sign.

### Acceptance criteria

- [x] Texts, strings, the memory configuration and the run sequence can be read
- [x] The settings can be read: time, date, day of the week, 12 or 24-hour format, speaker
- [x] Sign type, address, firmware and memory can be read
- [x] Dimensions are returned if the sign reports them, and are otherwise empty
- [x] No reply, an incomplete reply and a wrong checksum each give a clear error
- [x] Existing `ISign` implementations still compile
- [x] Unit tests cover parsing, including the manual's example replies
- [x] The CLI can show the sign's details and read a text or string
- [x] `docs/protocol.md` covers reading, including what was checked on a real sign

### Open questions

To answer on a real sign, with only that sign connected:

- [x] Does the sign reply at 38400 baud, 8 data bits, no parity, 1 stop bit? Yes.
- [x] Is the reply in the 1-byte format, or the 3-byte format we send? The same format as the request.
- [x] What sign type does the TeleCaster report? It never replies to `F-`, but it answers to type `b`, a 4160C.

### Possible future work (out of scope for this branch)

- Pictures, counters, temperature, dimming and full memory dumps
- Choosing one sign from several on the same cable
- A lookup table of the features each sign type supports

---

## Work Log

*Add entries here as tasks are completed. Format: `[date] - What was done and why`*

- 2026-12-31 — Branch created, WIP file started.
- 2026-12-31 — Added `ISign.Read`, implemented it in `Sign` and `FakeSign`, and added `ReadDayOfWeek` as the first request because the manual has a full example reply. Unit tested, but not tried on a sign.
- 2026-12-31 — Added `ReadText` and `ReadString`, tested with the manual's example replies (tables 46 and 59). Not tried on a sign.
- 2026-12-31 — Tried every request on the TeleCaster. Changed `Sign.Read` to send 1-byte requests, because the sign replies in the format of the request. Read a priority message back correctly.
- 2026-12-31 — Fixed underscores in messages, which could make the sign lose the whole message. Apps that typed `_5F` themselves will now see those characters, so mention it in the release notes.
- 2026-12-31 — Added `ReadMemoryConfiguration` and `ReadRunSequence`, tested with the TeleCaster's own replies. Start and stop times are left as the sign's codes.
- 2026-12-31 — Added `ReadTime`, `ReadDate`, `ReadTimeFormat` and `ReadSpeakerEnabled`. `ReadDate` returns null if the date was never set.
- 2026-12-31 — Set the TeleCaster's clock from the computer and read it back correctly.
- 2026-12-31 — Added `ReadSignInfo`, `ReadMemoryPool`, `ReadSerialErrors`, `ReadDimensions`, `ReadFirmwareVersions` and `ReadSignIdentity`. Only the last has no real reply to test with.
- 2026-12-31 — Added `info`, `read-text` and `read-string` to the CLI, and tried them on the TeleCaster.
- 2026-12-31 — Updated `docs/protocol.md` and both READMEs.
- 2026-12-31 — Read a string with a value from the TeleCaster, using `string-setup` and `string-update`. This replaced its 11 empty texts (`A` to `K`, 4F43 bytes, times FFFE, unlocked) with text `A` and string `1`. The sign now reports the text and run sequence as locked, although we send `U`. The raw replies are `E$AAL0040FFFF1BL00200000` and `E.TLA`, so it isn't our parser.

---

## TODO / Up Next

- [ ] Before the next NuGet release, update the version, description and release notes. Mention the underscore change.
