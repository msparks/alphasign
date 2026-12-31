using NogginSign.Protocols.Alpha.Constants;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace NogginSign.Protocols.Alpha;

public class SignText : SizedSignFile
{
    private const int DefaultSize = 64;

    /// <summary>
    /// The most bytes that the escape, position and mode before the text can use. The sign stores these with the text.
    /// Special modes use two bytes, and always allowing for them means the mode can be changed later.
    /// </summary>
    private const int ModeFieldSize = 4;

    private const int MaxSize = 0xFFFF - ModeFieldSize;

    public Mode Mode { get; }

    public Position Position { get; }

    /// <summary>
    /// Is this message shown instead of all others
    /// </summary>
    public bool Priority { get; }

    public string Text { get; }

    private readonly Packet _packet;

    /// <summary>
    /// Creates a message for the sign.
    /// The default position and mode are different from the Python library, which uses MiddleLine and NormalRotate.
    /// </summary>
    /// <param name="text">The message. Use null or an empty string with <paramref name="priority"/> to clear the priority message.</param>
    /// <param name="label">The label of the file on the sign to write to. Not used for priority messages.</param>
    /// <param name="position">Where to show the message</param>
    /// <param name="mode">How to show the message</param>
    /// <param name="priority">Show this message instead of all others</param>
    /// <param name="size">
    /// The most characters to make room for when this is allocated with <see cref="AllocateMemory"/>.
    /// If this is not set it is 64, or longer if the message needs it.
    /// </param>
    public SignText(string text, string label = "A", Position position = Position.Fill, Mode mode = Mode.NormalAutoMode, bool priority = false, int? size = null)
        : base(label, text, size, DefaultSize, MaxSize)
    {
        Mode = mode;
        Position = position;
        Priority = priority;
        Text = text;

        var modeField = ToModeField(position, mode);

        var content = !string.IsNullOrEmpty(Text)
            ? $"{CommandCodes.WRITE_TEXT}{(priority ? "0" : Label)}{modeField}{Text}"
            : $"{CommandCodes.WRITE_TEXT}{(priority ? "0" : Label)}";
        _packet = new Packet(content);
    }

    /// <summary>
    /// Creates a message from several sections, such as a top line and a bottom line that show at the same time.
    /// The sign needs to be tall enough for two lines to do that.
    /// Sections with the same position are shown one after the other.
    /// </summary>
    /// <param name="sections">The sections, in order. Any without text are left out.</param>
    /// <param name="label">The label of the file on the sign to write to. Not used for priority messages.</param>
    /// <param name="priority">Show this message instead of all others. This clears the priority message if no section has text.</param>
    /// <param name="size">
    /// The most characters to make room for when this is allocated with <see cref="AllocateMemory"/>.
    /// Each section after the first uses at least three more than its text.
    /// </param>
    public static SignText FromSections(IEnumerable<TextSection> sections, string label = "A", bool priority = false, int? size = null)
    {
        var all = sections?.ToList();
        if (all == null || all.Count == 0)
        {
            throw new ArgumentException("Give at least one section", nameof(sections));
        }

        var used = all.Where(s => !string.IsNullOrEmpty(s.Text)).ToList();
        var first = used.FirstOrDefault() ?? all[0];
        var others = used.Skip(1).Select(s => ToModeField(s.Position, s.Mode) + s.Text);

        return new SignText(first.Text + string.Concat(others), label, first.Position, first.Mode, priority, size);
    }

    private static string ToModeField(Position position, Mode mode)
    {
        return $"{PacketConstants.ESC}{position.ToCode()}{mode.ToCode()}";
    }

    public override string ToString()
    {
        return _packet.ToString();
    }

    internal override string ToAllocation()
    {
        var allocated = Size + ModeFieldSize;
        return $"{Label}A{CommandCodes.UNLOCKED}{allocated.ToString("X4", CultureInfo.InvariantCulture)}FFFF";
    }

}



/*
 * 
 * """Class representing a TEXT file.

  This class is aliased as :class:`alphasign.Text` in :mod:`alphasign.__init__`.
  """

  def __init__(self, data=None, label=None, size=None,
               position=None, mode=None, priority=False):
    """
    :param data: initial string to insert into object
    :param label: file label (default: "A")
    :param size: amount of bytes to allocate for object on sign (default: 64)
    :param position: constant from :mod:`alphasign.positions`
    :param mode: constant from :mod:`alphasign.modes`
    :param priority: set this text to be displayed instead of
                     all other TEXT files. Set to True with an empty message to
                     clear a priority TEXT.
    """
    if data is None:
      data = ""
    if label is None:
      label = "A"
    if size is None:
      size = 64
    if len(data) > size:
      size = len(data)
    if size > 125:
      size = 125
    if size < 1:
      size = 1
    if position is None:
      position = positions.MIDDLE_LINE
    if mode is None:
      mode = modes.ROTATE

    self.label = label
    self.size = size
    self.data = data
    self.position = position
    self.mode = mode
    self.priority = priority

  def __str__(self):
    # [WRITE_TEXT][File Label][ESC][Display Position][Mode Code]
    #   [Special Specifier][ASCII Message]

    if self.data:
      packet = Packet("%s%s%s%s%s%s" % (constants.WRITE_TEXT,
                                        (self.priority and "0" or self.label),
                                        constants.ESC,
                                        self.position,
                                        self.mode,
                                        self.data))
    else:
      packet = Packet("%s%s" % (constants.WRITE_TEXT,
                                (self.priority and "0" or self.label)))
    return str(packet)

  def __repr__(self):
    return repr(self.__str__())
*/
