using NogginSign.Constants;
using System.Globalization;

namespace NogginSign
{
	public class SignText : SignFile
    {
        private const int DefaultSize = 64;
        private const int MaxSize = 0xFFFF;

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

            var modeField = $"{PacketConstants.ESC}{position.ToCode()}{Mode.ToCode()}";

            var content = !string.IsNullOrEmpty(Text)
                ? $"{CommandCodes.WRITE_TEXT}{(priority ? "0" : Label)}{modeField}{Text}"
                : $"{CommandCodes.WRITE_TEXT}{(priority ? "0" : Label)}";
            _packet = new Packet(content);
        }

        public override string ToString()
        {
            return _packet.ToString();
        }

        internal override string ToAllocation()
        {
            return $"{Label}A{CommandCodes.UNLOCKED}{Size.ToString("X4", CultureInfo.InvariantCulture)}FFFF";
        }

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
