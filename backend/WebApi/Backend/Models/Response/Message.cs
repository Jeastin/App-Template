using System.Globalization;

namespace Backend.Models.Response
{
    /// <summary>   the types of messages. </summary>
    /// <remarks>   QAT Employee, 8/9/2016. </remarks>
    public enum MessageType
    {
        /// <summary>   / An enum constant representing the informational option. </summary>
        Informational,

        /// <summary>   / An enum constant representing the warning option. </summary>
        Warning,

        /// <summary>   / An enum constant representing the business error option. </summary>
        BusinessError,

        /// <summary>   / An enum constant representing the system error option. </summary>
        SystemError,

        /// <summary>   / An enum constant representing the validation option. </summary>
        Validation,

        /// <summary>   / An enum constant representing the internal option. </summary>
        Internal,

        /// <summary>   An enum constant representing the debug option. </summary>
        Debug,

        /// <summary>   An enum constant representing the lock warning option. </summary>
        LockWarning,
    }

    /// <summary>   structure to pass info to clients. </summary>
    /// <remarks>   Wednesday, January 11, 2017. </remarks>
    public class Message
    {
        private string[] separatingChars = { "||" };

        /// <summary>   Gets or sets the code used to determine the text, set from annotations usually. </summary>
        /// <value> The message code. </value>
        public string MsgCode { get; set; }

        /// <summary>   Gets or sets the text of the message to send to the client. </summary>
        /// <value> The message text. </value>
        public string MsgText { get; set; }

        /// <summary>   Gets or sets an enum to identify the urgency of a given message. </summary>
        /// <value> The type of the message. </value>
        public MessageType MsgType { get; set; }

        /// <summary>   Gets or sets information describing the additional. </summary>
        /// <value> Information describing the additional. </value>
        public string AdditionalInfo { get; set; }

    }

}


